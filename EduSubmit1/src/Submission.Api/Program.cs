//Khởi tạo ứng dụng ASP.NET Core
var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

var assignments = new List <AssignmentDto>
{
    new(1,"Bai tap RESTAPI","Thiet ke endpoint assignment va submission", true),
    new(2,"Bai tap Client","Viet console client goi API va xu ly ket qua", true)
};

var submissions =  new List<SubmissionDto>();


//Kiểm tra Server đã hoạt động hay chưa
//Đăng ký endpoint HTTP GET
app.MapGet("/",() => Results.Ok(new{
    service = "Submission.Api",
    status = "running",
}));

//Endpoint lấy danh sách bài tập: Khi phía client goijt GetFromJsonAsync<>(), server sẽ trả về toàn bộ danh sách
app.MapGet("/api/assignments",() => Results.Ok(assignments));

//Endpoint lấy chi tiết một bài tập
app.MapGet("/api/assignments/{assignmentId:int}",(int assignmentId)=>{
    var assignment = assignments.FirstOrDefault(item => item.Id == assignmentId);

    return assignment is null 
    ?Results.NotFound(new ApiError("ASSIGNMENT_NOT_FOUND","Không tìm thầy bài nộp"))
    :Results.Ok(assignment);
});

//Endpoint tạo lượt nộp bài mới: app.MapPost() đăng ký tuyến cho phương thức HTTP Post
// Khi phía client gửi await http.PostAsJsonAsync() thì MapPost() sẽ được thực hiện
app.MapPost("/api/assignments/{assignmentId:int}/submissions",
(int assignmentId, CreateSubmissionRequest request) => {
    var assignment = assignments.FirstOrDefault(item => item.Id == assignmentId);

    if(assignment is null){
        return Results.NotFound(new ApiError("ASSIGNMENT_NOT_FOUND","Không tìm thấy bài tập"));
    }

    if(!assignment.IsOpen){
        return Results.BadRequest(new ApiError("ASSIGNMENT_CLOSED","Bài tập đã hết hạn nộp"));
    }

    if(string.IsNullOrWhiteSpace(request.StudentCode) || string.IsNullOrWhiteSpace(request.RepositoryUrl)){
        return Results.BadRequest(new ApiError("INVALID_SUBMISSION","Thiếu mã sinh viên hoặc repository"));
    }

    var submission = new SubmissionDto(
        Id : Guid.NewGuid(),
        AssignmentId : assignmentId,
        StudentCode : request.StudentCode.Trim(),
        RepositoryUrl: request.RepositoryUrl.Trim(),
        Status: "received",
        ReceivedAt: DateTimeOffset.UtcNow
    );

    submissions.Add(submission);

    return Results.Created($"/api/submissions/{submission.Id}", submission);
});

//Endpoint đọc lại một lượt nộp khi client thực hiện await http.GetFromJsonAsync<>()
app.MapGet("/api/submissions/{submissionId:guid}",(Guid submissionId) =>{
    var submission = submissions.FirstOrDefault(item => item.Id == submissionId);

    return submission is null
    ? Results.NotFound(new ApiError("SUBMISSION_NOT_FOUND","Không tìm thầy bài nộp"))
    : Results.Ok(submission);
});

app.Run();

//DTO biểu diễn thông tin bài tập, Server trả DTO này khi client gọi
record AssignmentDto(
    int Id,
    string Title,
    string Description,
    bool IsOpen
);

//DTO đầu vào (khi nộp bài), chỉ chứa các trường Client được phép gửi khi tạo lượt nộp.
record CreateSubmissionRequest(
    string StudentCode,
    string RepositoryUrl
);

//DTO phản hồi, chứa thông tin lượt nộp sau khi Server xử lý thành công
record SubmissionDto(
    Guid Id,
    int AssignmentId,
    string StudentCode,
    string RepositoryUrl,
    string Status, 
    DateTimeOffset ReceivedAt
);

//DTO thông báo lỗi
record ApiError(
    string Code,
    string Message
);