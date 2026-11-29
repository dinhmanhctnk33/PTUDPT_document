// Nạp các namespace cần thiết cho phía máy khách:
// - System.Net: cung cấp enum HttpStatusCode (ví dụ HttpStatusCode.Created = 201) để kiểm tra kết 
//    quả REST.
// - System.Net.Http.Json: cung cấp các hàm mở rộng gửi/nhận JSON (GetFromJsonAsync, PostAsJsonAsync, ReadFromJsonAsync).
// - Microsoft.AspNetCore.SignalR.Client: cung cấp HubConnectionBuilder và HubConnection để kết 
//   nối SignalR Hub.
using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.SignalR.Client;

// Xác định địa chỉ URL gốc của máy chủ API/Hub:
// Nếu người dùng truyền tham số dòng lệnh đầu tiên (args[0]) thì dùng và cắt dấu '/' dư ở cuối 
// (TrimEnd('/'));
// nếu không truyền thì mặc định dùng "http://localhost:5000".
var apiBaseUrl = args.Length > 0 ? args[0].TrimEnd('/') : "http://localhost:5000";

// Khởi tạo HttpClient dùng để giao tiếp với RESTful API theo mô hình Yêu cầu - Phản hồi.
// Từ khóa 'using' bảo đảm giải phóng tài nguyên mạng khi chương trình kết thúc.
// - Thuộc tính BaseAddress: gán địa chỉ gốc (new Uri(apiBaseUrl)) để các lệnh gọi sau chỉ cần dùng 
//    đường dẫn tương đối.
using var http = new HttpClient
{
    BaseAddress = new Uri(apiBaseUrl)
};

// Bước 1 thiết lập SignalR phía Client: khởi tạo đối tượng kết nối HubConnection thông qua 
// HubConnectionBuilder.
// 'await using' bảo đảm đóng kết nối SignalR bất đồng bộ một cách gọn gàng khi chương trình thoát.
await using var connection = new HubConnectionBuilder()
// Chỉ định địa chỉ đầy đủ của Hub trên Server (phải khớp với 
// app.MapHub<SubmissionHub>("/hubs/submissions")).
    // - Tham số ($"{apiBaseUrl}/hubs/submissions"): URL điểm cuối SignalR Hub.
    .WithUrl($"{apiBaseUrl}/hubs/submissions")
   
 // Bật cơ chế tự động kết nối lại (mặc định thử lại sau 0s, 2s, 10s, 30s) nếu kết nối bị gián đoạn sau khi 
//  đã mở.
    // - Tham số: gọi không tham số.
.WithAutomaticReconnect()

    // Hoàn tất cấu hình và tạo ra thực thể HubConnection.
    .Build();

// Tạo TaskCompletionSource đóng vai trò tín hiệu đồng bộ hóa giữa callback nhận thông điệp SignalR
// và luồng thực thi chính của chương trình (giúp luồng chính biết khi nào trạng thái "graded" đã tới).
var gradedNotification = new TaskCompletionSource();

// Bước 2 thiết lập SignalR phía Client: đăng ký hàm xử lý (callback) lắng nghe thông điệp đẩy từ 
// Server.
// Cần phải đăng ký trước khi gọi StartAsync() để không bỏ lỡ thông điệp vừa kết nối đã gửi.
// - Kiểu tham số <SubmissionStatusMessage>: kiểu đối tượng JSON mà SignalR sẽ tự động giải tuần 
//   tự hóa.
// - Tham số 1 ("SubmissionStatusChanged"): tên sự kiện phải khớp chính xác với tên trong SendAsync 
//    ở Server.
// - Tham số 2 (message => { ... }): hàm lambda thực thi mỗi khi Server đẩy thông báo trạng thái mới 
//    về Client.
connection.On<SubmissionStatusMessage>("SubmissionStatusChanged", message =>
{
// In ra màn hình mã lượt nộp, trạng thái mới ("processing" hoặc "graded") và giờ cập nhật 
// (HH:mm:ss).
    Console.WriteLine(
        $"Thong bao SignalR: {message.SubmissionId} -> {message.Status} luc {message.UpdatedAt:HH:mm:ss}");

    // Kiểm tra nếu trạng thái nhận được là "graded" (đã chấm xong):
    if (message.Status == "graded")
    {
        // Đánh dấu gradedNotification hoàn tất để đánh thức luồng chính đang đợi ở Task.WhenAny(...).
        // Dùng TrySetResult() thay vì SetResult() để tránh ngoại lệ nếu sự kiện này lỡ kích hoạt hơn 1 lần.
        gradedNotification.TrySetResult();
    }
});

// Bước 3 thiết lập SignalR phía Client: mở kết nối bất đồng bộ tới SignalR Hub trên Server.
// - Tương tác Client <-> Server: Thực hiện bắt tay (handshake) với endpoint /hubs/submissions trên 
// Server,  thương lượng giao thức truyền tải (ưu tiên WebSocket) và thiết lập kênh giao tiếp lâu dài.
await connection.StartAsync();
Console.WriteLine("Da ket noi SignalR.");

// Gọi REST API GET "/api/assignments" để lấy danh sách bài tập hiện có trên Server.
// - Tương tác Client <-> Server: Gửi HTTP GET tới app.MapGet("/api/assignments", ...) trên Server
//   và giải mã JSON phản hồi thành List<AssignmentDto>.
// - Kiểu tham số <List<AssignmentDto>>: kiểu dữ liệu đích sau khi giải mã JSON.
// - Tham số ("/api/assignments"): đường dẫn tương đối của endpoint REST.
var assignments = await http.GetFromJsonAsync<List<AssignmentDto>>("/api/assignments");

// Lấy bài tập đầu tiên trong danh sách (hoặc null nếu danh sách rỗng/null).
var selectedAssignment = assignments?.FirstOrDefault();
if (selectedAssignment is null)
{
    Console.WriteLine("Khong co bai tap nao de nop.");
    return;
}

// In mã và tên bài tập vừa chọn được từ REST API.
Console.WriteLine($"Chon bai tap: {selectedAssignment.Id} {selectedAssignment.Title}");

// Tạo đối tượng dữ liệu yêu cầu nộp bài (payload) chuẩn bị gửi lên Server qua REST POST.
// - Tham số StudentCode: mã sinh viên ("SV001").
// - Tham số RepositoryUrl: đường dẫn kho mã nguồn bài nộp của sinh viên.
var createRequest = new CreateSubmissionRequest(
    StudentCode: "SV001",
    RepositoryUrl: "https://example.com/sv001/signalr");

// Gửi yêu cầu HTTP POST tới Server để tạo một lượt nộp mới cho bài tập đã chọn.
// - Tương tác Client <-> Server: Kích hoạt handler 
//   app.MapPost("/api/assignments/{assignmentId:int}/submissions", ...)
//   trên Server; Server sẽ lưu lượt nộp, chạy nền SimulateGradingAsync và trả về HTTP 201 Created.
// - Tham số 1 ($"/api/assignments/{selectedAssignment.Id}/submissions"): URI endpoint tạo lượt nộp.
// - Tham số 2 (createRequest): đối tượng tự động tuần tự hóa thành JSON gửi trong body yêu cầu POST.
var createResponse = await http.PostAsJsonAsync(
    $"/api/assignments/{selectedAssignment.Id}/submissions",
    createRequest);

// Kiểm tra mã trạng thái HTTP phản hồi từ Server: nếu khác 201 Created (ví dụ 400 hoặc 404)
// thì gọi hàm PrintApiErrorAsync để in chi tiết lỗi và kết thúc chương trình.
if (createResponse.StatusCode != HttpStatusCode.Created)
{
    await PrintApiErrorAsync(createResponse);
    return;
}

// Đọc nội dung JSON từ phản hồi HTTP 201 Created thành đối tượng SubmissionDto
// để lấy mã định danh lượt nộp (createdSubmission.Id) và trạng thái khởi tạo ("received").
// - Kiểu tham số <SubmissionDto>: kiểu dữ liệu đích cần giải mã.
var createdSubmission = await createResponse.Content.ReadFromJsonAsync<SubmissionDto>();
if (createdSubmission is null)
{
    Console.WriteLine("Khong doc duoc phan hoi tao luot nop.");
    return;
}

// In mã lượt nộp (Guid) vừa được Server cấp phát và trạng thái REST ban đầu ("received").
Console.WriteLine($"Da tao luot nop: {createdSubmission.Id}");
Console.WriteLine($"Trang thai REST ban dau: {createdSubmission.Status}");

// Gọi phương thức "WatchSubmission" trên SubmissionHub của Server thông qua kết nối SignalR đã mở.
// - Tương tác Client <-> Server: Client gửi lệnh gọi hàm từ xa lên Hub; Server thực thi
//   Groups.AddToGroupAsync(Context.ConnectionId, $"submission:{createdSubmission.Id}") để đưa Client này
//   vào đúng nhóm nhận thông báo trạng thái của lượt nộp vừa tạo.
// - Tham số 1 ("WatchSubmission"): tên phương thức công khai định nghĩa trong lớp SubmissionHub trên Server.
// - Tham số 2 (createdSubmission.Id.ToString()): tham số truyền cho WatchSubmission(string submissionId).
await connection.InvokeAsync("WatchSubmission", createdSubmission.Id.ToString());
Console.WriteLine("Dang cho thong bao trang thai tu may chu...");

// Chờ bất đồng bộ cho đến khi MỘT TRONG HAI tác vụ hoàn tất trước:
// 1. gradedNotification.Task: hoàn tất khi callback SignalR nhận được trạng thái "graded" từ Server (sau ~3s).
// 2. Task.Delay(TimeSpan.FromSeconds(10)): bộ đếm hết hạn (timeout) 10s phòng trường hợp mất thông báo.
// - Tham số 1 (gradedNotification.Task): tác vụ chờ sự kiện "graded" qua SignalR.
// - Tham số 2 (Task.Delay(...)): tác vụ chờ tối đa 10 giây.
var completed = await Task.WhenAny(
    gradedNotification.Task,
    Task.Delay(TimeSpan.FromSeconds(10)));

// Nếu tác vụ hoàn tất trước không phải là gradedNotification.Task nghĩa là đã hết 10 giây mà chưa 
// nhận được "graded".
if (completed != gradedNotification.Task)
{
    Console.WriteLine("Qua thoi gian cho thong bao graded.");
}

// Gọi lại REST API GET "/api/submissions/{id}" sau khi kết thúc theo dõi thời gian thực.
// - Tương tác Client <-> Server: Gửi HTTP GET tới app.MapGet("/api/submissions/{submissionId:guid}", ...)
//   để đọc trạng thái mới nhất lưu trên Server, xác nhận kênh thời gian thực không phải nguồn sự thật duy nhất.
// - Kiểu tham số <SubmissionDto>: kiểu dữ liệu đích giải mã từ JSON phản hồi.
// - Tham số ($"/api/submissions/{createdSubmission.Id}"): đường dẫn tài nguyên lượt nộp vừa tạo.
var latestSubmission = await http.GetFromJsonAsync<SubmissionDto>(
    $"/api/submissions/{createdSubmission.Id}");

// In trạng thái cuối cùng đọc lại bằng REST API (kỳ vọng là "graded").
Console.WriteLine($"Trang thai doc lai bang REST: {latestSubmission?.Status}");

// Hàm hỗ trợ đọc nội dung lỗi JSON (ApiError) khi REST API trả về mã lỗi HTTP và in ra màn hình console.
// - Tham số response (HttpResponseMessage): đối tượng phản hồi HTTP chứa mã trạng thái và nội dung lỗi 
//    JSON.
static async Task PrintApiErrorAsync(HttpResponseMessage response)
{
    // Giải mã phần thân phản hồi lỗi thành đối tượng ApiError (Code, Message).
    var error = await response.Content.ReadFromJsonAsync<ApiError>();
    // In mã số HTTP (ví dụ 400), tên trạng thái (BadRequest), mã lỗi nghiệp vụ và thông điệp lỗi.
    Console.WriteLine($"{(int)response.StatusCode} {response.StatusCode}: {error?.Code} {error?.Message}");
}

// Các record DTO phía Client, khai báo khớp thuộc tính với phía Server để tuần tự hóa/giải tuần tự hóa JSON:

// DTO thông tin bài tập nhận từ GET /api/assignments.
record AssignmentDto(
    int Id,
    string Title,
    string Description,
    bool IsOpen
);

// DTO dữ liệu gửi lên khi gọi POST tạo lượt nộp mới.
record CreateSubmissionRequest(
    string StudentCode,
    string RepositoryUrl
);

// DTO thông tin lượt nộp nhận về từ POST tạo lượt nộp và GET đọc lại trạng thái lượt nộp.
record SubmissionDto(
    Guid Id,
    int AssignmentId,
    string StudentCode,
    string RepositoryUrl,
    string Status,
    DateTimeOffset ReceivedAt,
    DateTimeOffset UpdatedAt
);

// DTO thông điệp trạng thái Server đẩy xuống qua sự kiện SignalR "SubmissionStatusChanged".
record SubmissionStatusMessage(
    Guid SubmissionId,
    string Status,
    DateTimeOffset UpdatedAt
);

// DTO thông tin lỗi chuẩn hóa khi REST API trả về lỗi nghiệp vụ/đầu vào.
record ApiError(
    string Code,
    string Message
);
