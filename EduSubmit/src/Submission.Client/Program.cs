// Khai báo thư viện
using System.Net;
using System.Net.Http.Json;

// Cấu hình địa chỉ API
var apiBaseUrl = args.Length > 0 ? args[0] : "http://localhost:5000";

// Khởi tạo HttpClient
using var http = new HttpClient {BaseAddress = new Uri(apiBaseUrl)};

//Yêu cầu lấy danh sách bài tập từ server
//Quy trình gửi một HTTP request GET, nhận HTTP response trả về và tự động chuyển đổi JSON thành đối tượng C
// Các bước hoạt động :
//1.Ghép địa chỉ URL hoàn chỉnh: Lấy http.BaseAddress ghép với đường dẫn "/api/assignments" 
// thành http://localhost:5000/api/assignments
//2.Gửi HTTP GET request
//3.Chờ bất đồng bộ: await giúp luồng hiện tại không bị treo trong lúc chờ mạng truyền đi và chờ Server xử lý
//4.Kiểm tra trạng thái thành công: GetFromJsonAsync kiểm tra response từ Server.
//5.Đọc và chuyển JSON thành đối tượng C
//GetFromJsonAsync: Gửi một yêu cầu HTTP GET tới địa chỉ chỉ định, tự động kiểm tra trạng thái thành công và
// chuyển JSON thành đối tượng C
var assignments = await http.GetFromJsonAsync<List<AssignmentDto>>("/api/assignments");

// In danh sách
Console.WriteLine("Danh sach bai tap dang mo:");
foreach (var assignment in assignments ?? []) {
    Console.WriteLine($"- {assignment.Id}: {assignment.Title}");
}

// Chọn bài tập - nếu không có danh sách bài tập mặc định chọn mã 1
var selectedAssignmentId = assignments?.FirstOrDefault()?.Id ?? 1;

// Tạo DTO yêu cầu
var createRequest = new CreateSubmissionRequest(
    StudentCode: "SV001",
    RepositoryUrl: "https://example.com/sv001/rest-api"
);

// Gửi yêu cầu tạo 1 lượt nộp: 
//PostAsJsonAsync thực hiện các bước:
// 1. Chuyển đối tượng C# thành JSON.
// 2. Đóng gói JSON vào HTTP request body.
// 3. Gửi phương thức POST đến Server.
// 4. Nhận phản hồi HTTP và trả về HttpResponseMessage.
var createResponse = await http.PostAsJsonAsync(
    $"/api/assignments/{selectedAssignmentId}/submissions",
    createRequest
);

// Kiểm tra mã trạng thái HTTP
if (createResponse.StatusCode != HttpStatusCode.Created) {
    await PrintApiErrorAsync(createResponse);
    return;
}

// Lấy thông tin lượt nộp vừa tạo
var createdSubmission = await createResponse.Content.ReadFromJsonAsync<SubmissionDto>();

Console.WriteLine();
Console.WriteLine($"Da tao luot nop: {createdSubmission?.Id}");
Console.WriteLine($"Trang thai ban dau: {createdSubmission?.Status}");

// Đọc lại thông tin lượt nộp với Id cụ thể
var detail = await http.GetFromJsonAsync<SubmissionDto>($"/api/submissions/{createdSubmission?.Id}");
Console.WriteLine($"Doc lai luot nop: {detail?.StudentCode} - {detail?.RepositoryUrl}");

// // Gửi một request không hợp lệ
// var invalidResponse = await http.PostAsJsonAsync(
//     $"/api/assignments/{selectedAssignmentId}/submissions",
//     new CreateSubmissionRequest(StudentCode: "", RepositoryUrl: "")
// );

// Console.WriteLine();
// Console.WriteLine($"Thu gui request loi: {(int)invalidResponse.StatusCode} {invalidResponse.StatusCode}");


// Hàm xử lý các phản hồi HTTP lỗi.
await PrintApiErrorAsync(invalidResponse);

// Khai báo async: Cho phép bên trong hàm dùng từ khóa await
// Task: Kiểu trả về đại diện cho một tác vụ bất đồng bộ không trả về giá trị cụ thể.
// Khi caller gọi await PrintApiErrorAsync(response), nó sẽ chờ hàm in lỗi xong rồi mới chạy tiếp.
static async Task PrintApiErrorAsync(HttpResponseMessage response) {
    if (response.IsSuccessStatusCode) {
        return;
    }
    var error = await response.Content.ReadFromJsonAsync<ApiError>();
    Console.WriteLine($"{error?.Code}: {error?.Message}");
}

record AssignmentDto(
    int Id,
    string Title,
    string Description,
    bool IsOpen
);

record CreateSubmissionRequest(
    string StudentCode,
    string RepositoryUrl
);

record SubmissionDto(
    Guid Id,
    int AssignmentId,
    string StudentCode,
    string RepositoryUrl,
    string Status,
    DateTimeOffset ReceivedAt
);

record ApiError(
    string Code,
    string Message
);