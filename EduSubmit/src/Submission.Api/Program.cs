// Khởi tạo ứng dụng ASP.NET Core
var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

// Danh sách các bài tập được Server cung cấp
var assignments = new List<AssignmentDto>
{
    new(1, "Bai tap REST API", "Thiet ke endpoint assignment va submission", true),
    new(2, "Bai tap Client", "Viet console client goi API va xu ly ket qua", true)
};

// Danh sách lượt nộp bài
var submissions = new List<SubmissionDto>();

// endpoint kiểm tra Server đã hoạt động hay chưa
// Đăng ký endpoint HTTP GET. 
// MapGet(pattern, handler): 
// pattern là đường dẫn endpoint lắng nghe
// handler hàm xử lý khi có request khớp với pattern; thường viết ở dạng biểu thức dạng lambda (hàm ẩn)
// lambda: lambda expression (() => ...); (tham_so) => { ... }); (async Task<...>):kiểu hàm đồng bộ/bất đồng bộ
// "/": đường dẫn gốc của API. Chính là "http://localhost:5000" lấy khi chạy lệnh dotnet run
// Results.Ok(): trả về HTTP status code 200 OK kèm dữ liệu phản hồi
// new {..}: tạo đối tượng nặc danh có 2 thuộc tính.
app.MapGet("/", () => Results.Ok(new {
    service = "Submission.Api",
    status = "running"
}));


//Endpoint lấy danh sách bài tập: Khi client gọi GetFromJsonAsync<>(), server trả về toàn bộ danh sách
app.MapGet("/api/assignments", () => Results.Ok(assignments));

//Lấy chi tiết 1 bài tập
//FirstOrDefault() tìm phần tử đầu tiên thỏa mãn điều kiện item => item.Id == assignmentId
app.MapGet("/api/assignments/{assignmentId:int}", (int assignmentId) => {
    var assignment = assignments.FirstOrDefault(item => item.Id == assignmentId);
    
    return assignment is null
        ? Results.NotFound(new ApiError("ASSIGNMENT_NOT_FOUND", "Khong tim thay bai tap."))
        : Results.Ok(assignment);
});
//Hàm bên trên là bản rút gọn của phương thức sau:
// app.MapGet("/api/assignments/{assignmentId:int}",(int assignmentId) => {
//     var assignment = assignments.FirstOrDefault(item =>item.Id == assignmentId);
//     if(assignment is null) return Results.NotFound(new ApiError("ASSIGNMENT_NOT_FOUND", "Khong tim thay bai tap."));
//     else return Results.Ok(assignment);
// });

//=> Tạm thời có thể hiểu: với mỗi GET trên client cần có một endpoint xử lý cho Get này

// Endpoint tạo lượt nộp bài mới: app.MapPost() đăng ký tuyến cho phương thức HTTP POST
// Khi client gửi await http.PostAsJsonAsync() thì MapPost() được thực hiện
//MapPost(pattern, handler) có 2 tham số chính
//"assignments" tài nguyên cha; "1" mã bài tập; "submissions" tập lượt nộp thuộc bài tập 1
app.MapPost("/api/assignments/{assignmentId:int}/submissions", 
   //assignmentId mã bài tập trong URL; request  
(int assignmentId, CreateSubmissionRequest request) => {
    var assignment = assignments.FirstOrDefault(item => item.Id == assignmentId);
    
    if (assignment is null) {
        return Results.NotFound(new ApiError("ASSIGNMENT_NOT_FOUND", "Khong tim thay bai tap."));
    }
    
    if (!assignment.IsOpen) {
        return Results.BadRequest(new ApiError("ASSIGNMENT_CLOSED", "Bai tap da dong nop bai."));
    }
    
    if (string.IsNullOrWhiteSpace(request.StudentCode) || string.IsNullOrWhiteSpace(request.RepositoryUrl)) {
        return Results.BadRequest(new ApiError("INVALID_SUBMISSION", "Thieu ma sinh vien hoac repository."));
    }

    var submission = new SubmissionDto(
        Id: Guid.NewGuid(),
        AssignmentId: assignmentId,
        StudentCode: request.StudentCode.Trim(),
        RepositoryUrl: request.RepositoryUrl.Trim(),
        Status: "received",
        ReceivedAt: DateTimeOffset.UtcNow
    );

    // Thêm dữ liệu vào danh sách
    submissions.Add(submission);

    // Trả về kết quả tạo tài nguyên cho client
    return Results.Created($"/api/submissions/{submission.Id}", submission);
});

// Endpoint đọc lại một lượt nộp khi client thực hiện: await http.GetFromJsonAsync<>()
app.MapGet("/api/submissions/{submissionId:guid}", (Guid submissionId) => {
    var submission = submissions.FirstOrDefault(item => item.Id == submissionId);
    return submission is null
        ? Results.NotFound(new ApiError("SUBMISSION_NOT_FOUND", "Khong tim thay luot nop."))
        : Results.Ok(submission);
});
//Hàm bên trên là bản rút gọn của phương thức sau:
// app.MapGet("/api/submissions/{submissionId:guid}",(Guid submissionId) => {
//     var submission = submissions.FirstOrDefault(item =>item.Id == submissionId);
//     if(submission is null) return Results.NotFound(new ApiError("SUBMISSION_NOT_FOUND", "Khong tim thay luot nop."));
//     else return Results.Ok(submission);
// });

app.Run();

// DTO biểu diễn thông tin bài tập. Server trả DTO này khi Client gọi
record AssignmentDto(
    int Id,
    string Title,
    string Description,
    bool IsOpen
);

// DTO đầu vào. Chỉ chứa các trường Client được phép gửi khi tạo lượt nộp.
record CreateSubmissionRequest(
    string StudentCode,
    string RepositoryUrl
);

// DTO phản hồi, chứa thông tin lượt nộp sau khi Server xử lý thành công.
record SubmissionDto(
    Guid Id,
    int AssignmentId,
    string StudentCode,
    string RepositoryUrl,
    string Status,
    DateTimeOffset ReceivedAt
);

// DTO thông báo lỗi.
record ApiError(
    string Code,
    string Message
);