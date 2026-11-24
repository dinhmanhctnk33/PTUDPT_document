using System.Net;
using System.Net.Http.Json;

// Cấu hình địa chỉ API (mặc định http://localhost:5000 hoặc truyền qua tham số dòng lệnh)
var apiBaseUrl = args.Length > 0 ? args[0] : "http://localhost:5000";

// Khởi tạo HttpClient
using var http = new HttpClient { BaseAddress = new Uri(apiBaseUrl) };

// 1. Kiểm tra A1 khi chưa có công việc (kỳ vọng trả về danh sách rỗng [])
var initialTasks = await http.GetFromJsonAsync<List<TaskItem>>("/api/tasks");
Console.WriteLine($"So luong cong viec ban dau: {initialTasks?.Count ?? 0}");

// 2. Kiểm tra A3: Tạo một công việc mới hợp lệ
var createRequest = new CreateTaskRequest(Title: "Chuan bi bai thuyet trinh");
var createResponse = await http.PostAsJsonAsync("/api/tasks", createRequest);

if (createResponse.StatusCode != HttpStatusCode.Created)
{
    await PrintApiErrorAsync(createResponse);
    return;
}

var createdTask = await createResponse.Content.ReadFromJsonAsync<TaskItem>();
Console.WriteLine();
Console.WriteLine($"Da tao cong viec: Id={createdTask?.Id}, Title='{createdTask?.Title}', IsDone={createdTask?.IsDone}");
Console.WriteLine($"Location Header: {createResponse.Headers.Location}");

// 3. Kiểm tra A1 sau khi đã thêm công việc
var allTasks = await http.GetFromJsonAsync<List<TaskItem>>("/api/tasks");
Console.WriteLine();
Console.WriteLine("Danh sach cong viec hien tai:");
foreach (var task in allTasks ?? [])
{
    Console.WriteLine($"- [{task.Id}] {task.Title} (Hoan thanh: {task.IsDone})");
}

// 4. Kiểm tra A2: Đọc chi tiết công việc theo Id vừa tạo
var detailTask = await http.GetFromJsonAsync<TaskItem>($"/api/tasks/{createdTask?.Id}");
Console.WriteLine();
Console.WriteLine($"Doc chi tiet cong viec {detailTask?.Id}: {detailTask?.Title}");

// 5. Kiểm tra A4: Gửi request có Title chỉ chứa khoảng trắng (kỳ vọng 400 Bad Request)
var invalidResponse = await http.PostAsJsonAsync(
    "/api/tasks",
    new CreateTaskRequest(Title: "   ")
);
Console.WriteLine();
Console.WriteLine($"Thu gui request loi (Title rong): {(int)invalidResponse.StatusCode} {invalidResponse.StatusCode}");
await PrintApiErrorAsync(invalidResponse);

// 6. Kiểm tra A2 với Id không tồn tại (kỳ vọng 404 Not Found)
var notFoundResponse = await http.GetAsync("/api/tasks/999");
Console.WriteLine();
Console.WriteLine($"Thu tim Id khong ton tai: {(int)notFoundResponse.StatusCode} {notFoundResponse.StatusCode}");
await PrintApiErrorAsync(notFoundResponse);

// Hàm tiện ích đọc và in thông báo lỗi JSON từ Server
static async Task PrintApiErrorAsync(HttpResponseMessage response)
{
    if (response.IsSuccessStatusCode)
    {
        return;
    }
    var error = await response.Content.ReadFromJsonAsync<ApiError>();
    Console.WriteLine($"-> Loi tu Server: {error?.Code} - {error?.Message}");
}

// --- CÁC ĐỊNH NGHĨA DTO ĐỒNG BỘ VỚI SERVER ---

record TaskItem(
    int Id,
    string Title,
    bool IsDone
);

record CreateTaskRequest(
    string Title
);

record ApiError(
    string Code,
    string Message
);