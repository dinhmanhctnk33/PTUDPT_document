// Nạp namespace của ASP.NET Core SignalR để sử dụng lớp cơ sở Hub, giao diện IHubContext<T>
// và các phương thức mở rộng đăng ký/ánh xạ Hub (AddSignalR, MapHub).
using Microsoft.AspNetCore.SignalR;

// Tạo đối tượng WebApplicationBuilder để cấu hình máy chủ web, đọc tham số dòng lệnh (args)
// và chuẩn bị DI container (builder.Services).
// - Tham số args (string[]): mảng đối số truyền từ dòng lệnh khi khởi chạy (ví dụ: --urls http://localhost:5000).
var builder = WebApplication.CreateBuilder(args);

// Đăng ký các dịch vụ cốt lõi của SignalR (quản lý kết nối, quản lý nhóm, tuần tự hóa thông điệp)
// vào DI container của ASP.NET Core (Bước 1 trong thiết lập SignalR trên Server).
// - Tham số: gọi không tham số (dùng cấu hình mặc định của SignalR).
builder.Services.AddSignalR();

// Xây dựng thực thể WebApplication (app) từ các cấu hình và dịch vụ đã đăng ký trong builder.
// Từ sau dòng này, ứng dụng chuyển sang giai đoạn ánh xạ các tuyến (route) HTTP và SignalR Hub.
var app = builder.Build();

// Khởi tạo danh sách bài tập mẫu
// đóng vai trò nguồn dữ liệu tài nguyên phục vụ endpoint REST GET /api/assignments.
var assignments = new List<AssignmentDto>
{
    // Tạo bài tập mẫu 1:
    // - Id = 1: mã định danh bài tập.
    // - Title = "Bai tap SignalR": tên bài tập.
    // - Description = "...": mô tả ngắn nội dung bài tập.
    // - IsOpen = true: trạng thái đang mở cho phép sinh viên nộp bài.
    new(1, "Bai tap SignalR", "Nhan thong bao trang thai bai nop theo thoi gian thuc", true),
    // Tạo bài tập mẫu 2 tương tự với Id = 2.
    new(2, "Bai tap REST API", "On lai API assignment va submission", true)
};

// Khởi tạo danh sách lưu các lượt nộp bài trong RAM và một đối tượng khóa (submissionsLock)
// để đồng bộ hóa truy cập đa luồng giữa các yêu cầu HTTP REST và tác vụ nền SimulateGradingAsync.
var submissions = new List<SubmissionDto>();
var submissionsLock = new object();

// Ánh xạ endpoint HTTP GET tại đường dẫn gốc "/" để kiểm tra nhanh máy chủ có đang chạy hay không.
// - Tham số 1 ("/"): mẫu đường dẫn (route pattern) của endpoint.
// - Tham số 2 (() => ...): delegate xử lý yêu cầu, trả về HTTP 200 OK kèm JSON thông tin dịch vụ.
app.MapGet("/", () => Results.Ok(new
{
    service = "Submission.RealtimeApi",
    status = "running"
}));

// Ánh xạ endpoint REST GET "/api/assignments" (Mô hình Yêu cầu - Phản hồi).
// - Tương tác Client <-> Server: Client gọi http.GetFromJsonAsync("/api/assignments"),
//   Server trả về HTTP 200 OK kèm danh sách assignments dạng JSON.
// - Tham số 1 ("/api/assignments"): đường dẫn tài nguyên danh sách bài tập.
// - Tham số 2 (() => Results.Ok(assignments)): hàm trả mã 200 OK cùng danh sách bài tập.

app.MapGet("/api/assignments", () => Results.Ok(assignments));

// Ánh xạ endpoint REST GET "/api/submissions/{submissionId:guid}" để truy vấn trạng thái một lượt 
// nộp cụ thể.
// - Tương tác Client <-> Server: Client gọi ở bước cuối (hoặc khi cần đồng bộ sau mất kết nối)
//   để đối soát nguồn trạng thái chuẩn từ API thay vì chỉ dựa vào kênh đẩy SignalR.
// - Tham số 1 ("/api/submissions/{submissionId:guid}"): đường dẫn có tham số route submissionId 
//    ràng buộc kiểu Guid.
// - Tham số 2 ((Guid submissionId) => ...): delegate nhận submissionId từ URL để tìm bản ghi tương 
//    ứng.
app.MapGet("/api/submissions/{submissionId:guid}", (Guid submissionId) =>
{
// Khóa vùng truy cập danh sách submissions để tránh xung đột với luồng nền đang cập nhật trạng 
// thái.
    // - Tham số submissionsLock: đối tượng làm khóa đồng bộ (Monitor lock).
    lock (submissionsLock)
    {
        // Tìm phần tử đầu tiên trong submissions có Id trùng với submissionId truyền vào.
        // - Tham số item => item.Id == submissionId: biểu thức điều kiện lọc theo mã lượt nộp.
        var submission = submissions.FirstOrDefault(item => item.Id == submissionId);

        // Nếu không tìm thấy (null) -> trả HTTP 404 Not Found kèm ApiError;
        // Nếu tìm thấy -> trả HTTP 200 OK kèm đối tượng submission hiện tại.
        return submission is null
            ? Results.NotFound(new ApiError("SUBMISSION_NOT_FOUND", "Khong tim thay luot nop."))
            : Results.Ok(submission);
    }
});

// Ánh xạ endpoint REST POST "/api/assignments/{assignmentId:int}/submissions" để tạo lượt nộp 
// mới.
// - Tương tác Client <-> Server:
//   1. Client gửi POST kèm JSON CreateSubmissionRequest.
//   2. Server kiểm tra hợp lệ, tạo SubmissionDto (status = "received"), lưu vào bộ nhớ.
//   3. Server kích hoạt tác vụ nền SimulateGradingAsync để đẩy trạng thái qua SignalR sau đó.
//   4. Server trả ngay HTTP 201 Created kèm createdSubmission.Id để Client dùng gọi 
//       WatchSubmission trên Hub.
// - Tham số 1 ("/api/assignments/{assignmentId:int}/submissions"): route chứa assignmentId kiểu int.
// - Tham số 2 (delegate xử lý):
//   + assignmentId (int): lấy từ route URL, xác định bài tập sinh viên đang nộp.
//   + request (CreateSubmissionRequest): giải mã từ JSON body do Client gửi lên 
//       (StudentCode, RepositoryUrl).
//   + hubContext (IHubContext<SubmissionHub>): được DI tự động truyền vào, cho phép mã ngoài 
//       lớp Hub vẫn có thể gửi thông điệp SignalR tới các Client đang kết nối.
app.MapPost("/api/assignments/{assignmentId:int}/submissions",
    (int assignmentId,
     CreateSubmissionRequest request,
     IHubContext<SubmissionHub> hubContext) =>
    {
        // Tìm bài tập theo assignmentId trong danh sách assignments.
        var assignment = assignments.FirstOrDefault(item => item.Id == assignmentId);

        // Kiểm tra bài tập có tồn tại không; nếu không -> trả HTTP 404 Not Found.
        if (assignment is null)
        {
            return Results.NotFound(new ApiError("ASSIGNMENT_NOT_FOUND", "Khong tim thay bai tap."));
        }

        // Kiểm tra bài tập có đang mở nộp bài không; nếu đã đóng -> trả HTTP 400 Bad Request.
        if (!assignment.IsOpen)
        {
            return Results.BadRequest(new ApiError("ASSIGNMENT_CLOSED", "Bai tap da dong nop bai."));
        }

        // Kiểm tra mã sinh viên và URL kho mã nguồn có bị rỗng hoặc toàn khoảng trắng không.
        // - Tham số request.StudentCode, request.RepositoryUrl: các chuỗi cần kiểm tra hợp lệ.
        if (string.IsNullOrWhiteSpace(request.StudentCode) ||
            string.IsNullOrWhiteSpace(request.RepositoryUrl))
        {
            return Results.BadRequest(new ApiError("INVALID_SUBMISSION", "Thieu ma sinh vien hoac repository."));
        }

        // Khởi tạo đối tượng lượt nộp mới với mã định danh duy nhất và trạng thái ban đầu "received".
        // - Id: Guid.NewGuid() sinh khóa duy nhất phân biệt lượt nộp này với mọi lượt nộp khác.
        // - AssignmentId: mã bài tập đã kiểm tra ở trên.
        // - StudentCode / RepositoryUrl: chuỗi đã cắt khoảng trắng thừa hai đầu bằng Trim().
        // - Status: "received" (đã tiếp nhận lượt nộp).
        // - ReceivedAt / UpdatedAt: mốc thời gian UTC hiện tại.
        var submission = new SubmissionDto(
            Id: Guid.NewGuid(),
            AssignmentId: assignmentId,
            StudentCode: request.StudentCode.Trim(),
            RepositoryUrl: request.RepositoryUrl.Trim(),
            Status: "received",
            ReceivedAt: DateTimeOffset.UtcNow,
            UpdatedAt: DateTimeOffset.UtcNow);

        // Khóa danh sách submissions và thêm lượt nộp mới vào bộ nhớ an toàn đa luồng.
        lock (submissionsLock)
        {
            submissions.Add(submission);
        }

        // Khởi chạy bất đồng bộ hàm mô phỏng chấm bài ở chế độ chạy để luồng HTTP POST trả về 
        // ngay 201 Created mà không bắt Client chờ 3 giây chấm xong.
        // - Tham số 1 (submission.Id): mã lượt nộp cần cập nhật trạng thái theo thời gian.
        // - Tham số 2 (submissions): danh sách lưu trữ lượt nộp trong bộ nhớ.
        // - Tham số 3 (submissionsLock): khóa đồng bộ khi tác vụ nền cập nhật danh sách.
        // - Tham số 4 (hubContext): ngữ cảnh Hub để tác vụ nền đẩy thông điệp SignalR về Client.
        _ = SimulateGradingAsync(submission.Id, submissions, submissionsLock, hubContext);

        // Trả về HTTP 201 Created kèm header Location trỏ tới URI tài nguyên mới và body JSON 
        // submission.
        // - Tham số 1 ($"/api/submissions/{submission.Id}"): đường dẫn truy vấn lại tài nguyên vừa tạo.
        // - Tham số 2 (submission): dữ liệu lượt nộp gửi trả về cho Client.
        return Results.Created($"/api/submissions/{submission.Id}", submission);
    });

// Ánh xạ lớp SubmissionHub vào tuyến "/hubs/submissions" (Bước 2 thiết lập SignalR trên Server).
// - Tương tác Client <-> Server: Client cấu hình .WithUrl("http://localhost:5000/hubs/submissions")
//   và gọi StartAsync() để kết nối vào đúng điểm cuối này.
// - Kiểu tham số <SubmissionHub>: lớp Hub xử lý giao tiếp thời gian thực.
// - Tham số "/hubs/submissions": đường dẫn endpoint dành riêng cho kết nối SignalR.
app.MapHub<SubmissionHub>("/hubs/submissions");

// Khởi chạy máy chủ web Kestrel và lắng nghe các yêu cầu HTTP REST cũng như kết nối SignalR đến.
app.Run();

// Hàm mô phỏng quá trình chấm bài chạy nền sau khi lượt nộp đã được tạo.
// - Tương tác Client <-> Server: Thay vì để Client thăm dò định kỳ (polling), hàm này chủ động đổi 
//    trạng thái sau từng khoảng trễ và gọi UpdateStatusAsync để đẩy thông báo thời gian thực xuống 
//    Client qua SignalR.
// - Tham số:
//   + submissionId (Guid): mã lượt nộp đang được xử lý.
//   + submissions (List<SubmissionDto>): danh sách lưu trạng thái các lượt nộp trên Server.
//   + submissionsLock (object): khóa đồng bộ truy cập đa luồng vào submissions.
//   + hubContext (IHubContext<SubmissionHub>): đối tượng dùng để phát thông điệp SignalR ra 
//       ngoài lớp Hub.
static async Task SimulateGradingAsync(
    Guid submissionId,
    List<SubmissionDto> submissions,
    object submissionsLock,
    IHubContext<SubmissionHub> hubContext)
{
    // Tạm dừng bất đồng bộ 1 giây để mô phỏng độ trễ trước khi bắt đầu chấm bài.
    // - Tham số TimeSpan.FromSeconds(1): khoảng thời gian chờ 1 giây (không chặn luồng hệ thống).
    await Task.Delay(TimeSpan.FromSeconds(1));

    // Chuyển trạng thái lượt nộp sang "processing" trong bộ nhớ và đẩy thông báo qua SignalR.
    await UpdateStatusAsync(submissionId, "processing", submissions, submissionsLock, hubContext);

    // Tạm dừng bất đồng bộ thêm 2 giây để mô phỏng thời gian chạy bộ test chấm bài.
    // - Tham số TimeSpan.FromSeconds(2): khoảng thời gian chờ 2 giây.
    await Task.Delay(TimeSpan.FromSeconds(2));

    // Chuyển trạng thái lượt nộp sang "graded" trong bộ nhớ và đẩy thông báo hoàn tất qua SignalR.
    await UpdateStatusAsync(submissionId, "graded", submissions, submissionsLock, hubContext);
}

// Hàm cập nhật trạng thái lượt nộp trong bộ nhớ đồng thời đẩy thông điệp SignalR tới đúng nhóm theo dõi.
// - Tương tác Client <-> Server: Kết nối dữ liệu lưu trữ trên Server với sự kiện 
//"SubmissionStatusChanged"  mà Client đã đăng ký lắng nghe bằng connection.On<SubmissionStatusMessage>("SubmissionStatusChanged", ...).

// - Tham số:
//   + submissionId (Guid): mã lượt nộp cần cập nhật.
//   + status (string): trạng thái mới ("processing" hoặc "graded").
//   + submissions (List<SubmissionDto>): danh sách lượt nộp trong bộ nhớ.
//   + submissionsLock (object): khóa đồng bộ khi đọc/ghi danh sách.
//   + hubContext (IHubContext<SubmissionHub>): ngữ cảnh Hub để gửi thông điệp tới nhóm Client.
static async Task UpdateStatusAsync(
    Guid submissionId,
    string status,
    List<SubmissionDto> submissions,
    object submissionsLock,
    IHubContext<SubmissionHub> hubContext)
{
    // Biến giữ bản ghi sau khi cập nhật để tạo thông điệp đẩy ra ngoài khối lock.
    SubmissionDto? updatedSubmission = null;

    // Khóa danh sách submissions để tìm và cập nhật bản ghi một cách an toàn.
    lock (submissionsLock)
    {
        // Tìm chỉ số (index) của lượt nộp có Id bằng submissionId.
        var index = submissions.FindIndex(item => item.Id == submissionId);
        if (index >= 0)
        {
            // Tạo bản sao mới của record SubmissionDto với Status và UpdatedAt mới 
            //(tính bất biến của record).
            updatedSubmission = submissions[index] with
            {
                Status = status,
                UpdatedAt = DateTimeOffset.UtcNow
            };
            // Ghi đè bản ghi đã cập nhật vào đúng vị trí trong danh sách.
            submissions[index] = updatedSubmission;
        }
    }

    // Nếu không tìm thấy lượt nộp thì thoát hàm, không gửi thông báo.
    if (updatedSubmission is null)
    {
        return;
    }

    // Đóng gói dữ liệu tối thiểu cần thiết để Client cập nhật giao diện/màn hình.
    // - Tham số 1 (updatedSubmission.Id): mã lượt nộp để Client nhận diện đúng bài nộp.
    // - Tham số 2 (updatedSubmission.Status): trạng thái mới ("processing" / "graded").
    // - Tham số 3 (updatedSubmission.UpdatedAt): thời điểm trạng thái được cập nhật.
    var message = new SubmissionStatusMessage(
        updatedSubmission.Id,
        updatedSubmission.Status,
        updatedSubmission.UpdatedAt);

    // Đẩy thông điệp theo cơ chế Server Push tới CHỈ nhóm Client đang theo dõi submissionId này:
    // - SubmissionGroups.ForSubmission(submissionId): tạo tên nhóm "submission:{submissionId}".
// - hubContext.Clients.Group(...): chọn tập kết nối thuộc nhóm đó (cô lập giữa các sinh viên/lượt    
//   nộp).
    // - SendAsync("SubmissionStatusChanged", message):
//   + Tham số 1 ("SubmissionStatusChanged"): tên phương thức sự kiện phía Client (phải khớp 
//        tuyệt đối với On<T>).
    //   + Tham số 2 (message): đối tượng dữ liệu tuần tự hóa thành JSON gửi xuống Client.
  
  await hubContext.Clients
        .Group(SubmissionGroups.ForSubmission(submissionId))
        .SendAsync("SubmissionStatusChanged", message);
}

// Lớp Hub của SignalR: đóng vai trò điểm giao tiếp thời gian thực giữa Client và Server.
// Kế thừa lớp cơ sở Hub để sử dụng các thuộc tính Context (thông tin kết nối hiện tại) và Groups 
//(quản lý nhóm).
sealed class SubmissionHub : Hub
{
// Phương thức công khai trên Hub để Client gọi từ xa thông qua     
// connection.InvokeAsync("WatchSubmission", id).
// - Tương tác Client <-> Server: Ngay sau khi nhận createdSubmission.Id từ REST POST, Client 
//   gọi hàm này để đăng ký kết nối hiện tại vào nhóm riêng của lượt nộp đó.
    // - Tham số submissionId (string): chuỗi biểu diễn mã Guid của lượt nộp mà Client muốn theo dõi.
    // - Giá trị trả về (Task): tác vụ bất đồng bộ hoàn tất khi Server đã thêm kết nối vào nhóm.
    public Task WatchSubmission(string submissionId)
    {
        // Thêm mã kết nối hiện tại của Client đang gọi (Context.ConnectionId)
        // vào nhóm có tên chuẩn hóa "submission:{submissionId}".
        // - Tham số 1 (Context.ConnectionId): định danh duy nhất của phiên kết nối SignalR vừa gọi 
        //    hàm.
        // - Tham số 2 (SubmissionGroups.ForSubmission(submissionId)): tên nhóm "submission:{submissionId}".
        return Groups.AddToGroupAsync(
            Context.ConnectionId,
            SubmissionGroups.ForSubmission(submissionId));
    }
}

// Lớp tiện ích tĩnh chuẩn hóa quy tắc đặt tên nhóm SignalR theo mã lượt nộp, bảo đảm tên nhóm lúc 
// thêm thành viên (WatchSubmission) và lúc phát tin (UpdateStatusAsync) luôn khớp nhau.
static class SubmissionGroups
{
    // Nạp chồng nhận tham số kiểu Guid, chuyển sang chuỗi và gọi phiên bản nhận string.
    // - Tham số submissionId (Guid): mã lượt nộp dạng Guid.
    public static string ForSubmission(Guid submissionId)
    {
        return ForSubmission(submissionId.ToString());
    }

    // Tạo chuỗi tên nhóm theo mẫu "submission:{submissionId}".
    // - Tham số submissionId (string): chuỗi mã lượt nộp.
    public static string ForSubmission(string submissionId)
    {
        return $"submission:{submissionId}";
    }
}

// Record DTO biểu diễn thông tin một bài tập trả về qua REST API GET /api/assignments.
// - Id: mã số bài tập; Title: tiêu đề; Description: mô tả; IsOpen: trạng thái mở/đóng nộp bài.
record AssignmentDto(
    int Id,
    string Title,
    string Description,
    bool IsOpen
);

// Record DTO biểu diễn dữ liệu đầu vào khi Client gửi POST tạo lượt nộp mới.
// - StudentCode: mã sinh viên; RepositoryUrl: địa chỉ kho mã nguồn bài làm của sinh viên.
record CreateSubmissionRequest(
    string StudentCode,
    string RepositoryUrl
);

// Record DTO biểu diễn toàn bộ thông tin một lượt nộp lưu trữ trên Server và trả về qua REST API.
// - Id: mã lượt nộp (Guid); AssignmentId: mã bài tập; StudentCode: mã SV; RepositoryUrl: URL kho 
//   mã;
// - Status: trạng thái hiện tại ("received" -> "processing" -> "graded");
// - ReceivedAt: thời điểm tiếp nhận; UpdatedAt: thời điểm cập nhật gần nhất.
record SubmissionDto(
    Guid Id,
    int AssignmentId,
    string StudentCode,
    string RepositoryUrl,
    string Status,
    DateTimeOffset ReceivedAt,
    DateTimeOffset UpdatedAt
);

// Record DTO biểu diễn gói tin thông báo đẩy qua SignalR khi trạng thái lượt nộp thay đổi.
// - SubmissionId: mã lượt nộp; Status: trạng thái mới; UpdatedAt: thời điểm cập nhật.
record SubmissionStatusMessage(
    Guid SubmissionId,
    string Status,
    DateTimeOffset UpdatedAt
);

// Record DTO chuẩn hóa cấu trúc phản hồi lỗi JSON khi REST API trả về mã 400 hoặc 404.
// - Code: mã lỗi định danh (ví dụ INVALID_SUBMISSION); Message: mô tả lỗi tiếng Việt không dấu.
record ApiError(
    string Code,
    string Message
);
