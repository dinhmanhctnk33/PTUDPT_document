using Microsoft.AspNetCore.SignalR;
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddSignalR();
var app = builder.Build();

var assignments = new List<AssignmentDto>
{
    new(1, "Bai tap SignalR", "Nhan thong bao trang thai bai nop theo thoi gian thuc", true),
    new(2, "Bai tap REST API", "On lai API assignment va submission", true)
};

var submissions = new List<SubmissionDto>();

//Trả về danh sách bài tập với mã truy cập là HTTP 200 OK
app.MapGet("/", () => Results.Ok(assignments));

//Fire-and-forget (gửi và quên) trong SignalR là kiểu giao tiếp một chiều mà bên gửi đẩy dữ liệu đi và không đứng chờ phản hồi, kết quả trả về hay xác nhận hoàn tất từ phía nhận
//Server: Tạo submission mới, lưu trực tiếp vào List không dùng lock, chạy SimulateGradingAsync
//Lock dùng để đảm bảo rằng chỉ một luồng có thể truy cập vào đoạn mã được bảo vệ bởi lock tại một thời điểm, tránh xung đột dữ liệu khi nhiều luồng cùng thao tác trên cùng một tài nguyên 
app.MapPost("/api/assignments/{assignmentId}/submissions",(int assignmentId, CreateSubmissionRequest request, IHubContext<SubmissionHub> hubContext) =>{
    // var assignment = assignments.FirstOrDefault(item => item.Id == assignmentId);
    // if(assignment is null)
    // {
    //     return Results.NotFound(new ApiError("ASSIGNMENT_NOT_FOUND", $"Không tìm thấy bài tập "));
    // }
    // if(string.IsNullOrWhiteSpace(request.StudentCode) || string.IsNullOrWhiteSpace(request.RepositoryUrl))
    // {
    //     return Results.BadRequest(new ApiError("INVALID_REQUEST", "StudentCode và RepositoryUrl không được để trống"));
    // }
    var submission = new SubmissionDto(
        Id: Guid.NewGuid(),
        AssignmentId: assignmentId,
        StudentCode: request.StudentCode.Trim(),
        RepositoryUrl: request.RepositoryUrl.Trim(),
        Status: "Received",
        ReceivedAt: DateTimeOffset.UtcNow,
        UpdatedAt: DateTimeOffset.UtcNow
    );

    //Thêm submission mới vào danh sách submissions
    submissions.Add(submission);

    //Gọi phương thức SimulateGradingAsync để mô phỏng quá trình chấm điểm
    //Kích hoạt tác vụ chấm mô phỏng
    _=SimulateGradingAsync(submission.Id, submissions, hubContext);
    return Results.Created($"/api/assignments/{assignmentId}/submissions/{submission.Id}", submission);
    
});

//Server truy xuất submission từ danh sách submissions và trả về 200 OK
app.MapGet("/api/submissions/{submissionId}", (Guid submissionId) =>
{
    var submission = submissions.FirstOrDefault(item => item.Id == submissionId);
    if(submission is null)
    {
        return Results.NotFound(new ApiError("SUBMISSION_NOT_FOUND", $"Không tìm thấy lượt nộp {submissionId}"));
    }
    return Results.Ok(submission);
});

//Ánh xạ lớp SubmissionHub vào tuyến hubs/submissions
//Hub là thành phần trung tâm của SignalR, nơi xử lý các kết nối và gửi/nhận dữ liệu giữa client và server
app.MapHub<SubmissionHub>("/hubs/submissions");

app.Run();


// =========================================================================
// 5. CÁC HÀM HỖ TRỢ (LOCAL FUNCTIONS) - Phải nằm TRƯỚC class và record
// =========================================================================

static async Task SimulateGradingAsync(Guid submissionId, List<SubmissionDto> submissions, IHubContext<SubmissionHub> hubContext)
{
    await Task.Delay(TimeSpan.FromSeconds(1));
    await UpdateSubmissionStatusAsync(submissionId, "Processing", submissions, hubContext);

    await Task.Delay(TimeSpan.FromSeconds(2));
    await UpdateSubmissionStatusAsync(submissionId, "Graded", submissions, hubContext);
}

static async Task UpdateSubmissionStatusAsync(Guid submissionId, string newStatus, List<SubmissionDto> submissions, IHubContext<SubmissionHub> hubContext)
{
    SubmissionDto? updatedSubmission = null;

    var index = submissions.FindIndex(item => item.Id == submissionId);
    if (index >= 0)
    {
        // Sửa submisions -> submissions và status -> newStatus
        updatedSubmission = submissions[index] with
        {
            Status = newStatus,
            UpdatedAt = DateTimeOffset.UtcNow
        };
        submissions[index] = updatedSubmission;
    }

    if (updatedSubmission is null)
    {
        return;
    }

    var message = new SubmissionStatusMessage(updatedSubmission.Id, updatedSubmission.Status, updatedSubmission.UpdatedAt);

    await hubContext.Clients
        .Group(SubmissionGroups.ForSubmission(submissionId))
        .SendAsync("SubmissionStatusChanged", message);
}

//Server: Thêm ContextConnectionId của Client vào nhóm "submission:{id}"
sealed class SubmissionHub : Hub
{
    public Task WatchSubmission(string submissionId)
    {
        return Groups.AddToGroupAsync(Context.ConnectionId, SubmissionGroups.ForSubmission(submissionId));
    }
}

static class SubmissionGroups
{
    public static string ForSubmission(Guid submissionId) => ForSubmission(submissionId.ToString());
    public static string ForSubmission(string submissionId) => $"submission:{submissionId}";
}

record AssignmentDto(int Id, string Title, string Description, bool IsOpen);
record CreateSubmissionRequest(string StudentCode, string RepositoryUrl);
record SubmissionDto(Guid Id, int AssignmentId, string StudentCode, string RepositoryUrl, string Status, DateTimeOffset ReceivedAt, DateTimeOffset UpdatedAt);
record SubmissionStatusMessage(Guid SubmissionId, string Status, DateTimeOffset UpdatedAt);
record ApiError(string Code, string Message);


