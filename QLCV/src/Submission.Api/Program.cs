// Khởi tạo ứng dụng ASP.NET Core Minimal API
var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

// Danh sách công việc lưu trên bộ nhớ RAM (khởi tạo rỗng theo yêu cầu A1)
var tasks = new List<TaskItem>();
var nextId = 1;

// Endpoint kiểm tra Server đã hoạt động hay chưa
app.MapGet("/", () => Results.Ok(new
{
    service = "Task.Api",
    status = "running"
}));

// A1. GET danh sách: Trả về JSON danh sách công việc (mã 200 OK). Khi chưa có công việc, trả về []
app.MapGet("/api/tasks", () => Results.Ok(tasks));

// A2. GET chi tiết: Tìm công việc theo Id
app.MapGet("/api/tasks/{id:int}", (int id) =>
{
    var task = tasks.FirstOrDefault(item => item.Id == id);

    return task is null
        ? Results.NotFound(new ApiError("TASK_NOT_FOUND", "Khong tim thay cong viec."))
        : Results.Ok(task);
});

// A3 & A4. POST tạo công việc mới kèm kiểm tra dữ liệu đầu vào
app.MapPost("/api/tasks", (CreateTaskRequest request) =>
{
    // A4. Kiểm tra dữ liệu: Title không được null, rỗng hoặc chỉ gồm khoảng trắng
    if (request is null || string.IsNullOrWhiteSpace(request.Title))
    {
        return Results.BadRequest(new ApiError("INVALID_TITLE", "Ten cong viec (Title) khong duoc de trong."));
    }

    // A3. Tạo Id số nguyên dương tự sinh, đặt IsDone = false mặc định
    var newTask = new TaskItem(
        Id: nextId++,
        Title: request.Title.Trim(),
        IsDone: false
    );

    // Thêm công việc vào danh sách trong bộ nhớ
    tasks.Add(newTask);

    // Trả về 201 Created kèm URI trỏ tới GET /api/tasks/{id} và đối tượng vừa tạo
    return Results.Created($"/api/tasks/{newTask.Id}", newTask);
});

app.Run();

// --- CÁC ĐỊNH NGHĨA DTO & MODEL (Dùng record giống file mẫu) ---

// Dữ liệu công việc
record TaskItem(
    int Id,
    string Title,
    bool IsDone
);

// DTO đầu vào tách biệt khi tạo công việc
record CreateTaskRequest(
    string Title
);

// DTO thông báo lỗi chuẩn hóa JSON
record ApiError(
    string Code,
    string Message
);