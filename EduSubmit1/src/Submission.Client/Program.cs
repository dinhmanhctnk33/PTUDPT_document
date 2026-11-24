//Khai báo thư viện
using System.Net;
using System.Net.Http.Json;

//Cấu hình địa chỉ API
var apiBaseUrl = args.Length > 0 ? args[0]: "http://localhost:5000";

//Khởi tạo HTTP Client
using var http = new HttpClient{BaseAddress = new Uri(apiBaseUrl)};

var assignments = await http.GetFromJsonAsync<List<AssignmentDto>>("/api/assignments");

//In danh sách
Console.WriteLine("Danh sách bài tập đang mở");
foreach(var assignment in assignments ?? []){
    Console.WriteLine($"-{assignment.Id}:{assignment.Title}");
}

//Chọn bài tập - nếu không có danh sách bài tập thì mặc định chọn 1
var selectedAssignmentId = assignments?.FirstOrDefault()?.Id ?? 1;

//Tạo DTO yêu cầu
var createRequest = new CreateSubmissionRequest(
    StudentCode: "SV001",
    RepositoryUrl:"https://example.com/sv001/rest-api"
);

//Gửi yêu cầu tạo một lượt nộp
var createResponse = await http.PostAsJsonAsync(
    $"/api/assignments/{selectedAssignmentId}/submissions",
    createRequest
);

//Kiểm tra mã trạng thái HTTP
if(createResponse.StatusCode != HttpStatusCode.Created){
    await PrintApiErrorAsync(createResponse);
    return;
}

//Lấy thông tin lượt nộp vừa tạo
var createdSubmission =  await createResponse.Content.ReadFromJsonAsync<SubmissionDto>();

Console.WriteLine();
Console.WriteLine($"Đã tạo lượt nộp: {createdSubmission?.Id}");
Console.WriteLine($"Trạng thái ban đầu:{createdSubmission?.Status}");

//Đọc lại thông tin lượt nộp với Id cụ thể
var detail = await http.GetFromJsonAsync<SubmissionDto>($"/api/submissions/{createdSubmission?.Id}");
Console.WriteLine($"Đọc lại lượt nộp:{detail?.StudentCode}-{detail?.RepositoryUrl}");
//Gửi một request không hợp lệ
var invalidResponse = await http.PostAsJsonAsync(
    $"/api/assignments/{selectedAssignmentId}/submissions",
    new CreateSubmissionRequest(StudentCode: "", RepositoryUrl: "")
);
Console.WriteLine();
Console.WriteLine($"Thử gửi request lỗi: {(int)invalidResponse.StatusCode} {invalidResponse.StatusCode}");
//Hàm xử lý các phản hồi HTTP lỗi
await PrintApiErrorAsync(invalidResponse);

static async Task PrintApiErrorAsync(HttpResponseMessage response){
    if(response.IsSuccessStatusCode){
        return;
    }
    var error = await response.Content.ReadFromJsonAsync<ApiError>();
    Console.WriteLine($"{error?.Code}:{error?.Message}");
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
