using Microsoft.AspNetCore.SignalR;
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddSignalR();
var app = builder.Build();

var assignments = new List<AssignmentDto>
{
    new Assignment { 1, "Math Homework", "Complete exercises 1-10 on page 23.", true },
    new Assignment { 2, "Science Project", "Build a model volcano and write a report on the eruption process.", true },
};

var submission = new List<SubmissionDto>();
var submissionLock = new object();

app.MapGet("/",()=> Results.Ok(new
{
    service = "SignalR.Api",
    status = "running"  
}));

//Lấy danh sách các bài tập
app.MapGet("/api/assignments",()=>Results.Ok(assignments));

//Lấy thông tin chi tiết của một bài tập
app.MapGet("/api/submissions/{submissionId:guid}",(Guid submissionId) =>
{
    lock (submissionLock)
    {
        var submission = submission.FirstOrDefault(item => item.Id == submissionId);
        return submission is null ? Results.NotFound(new ApiError("SUBMISSION_NOT_FOUND","Khong tim thay luot nop")) : Results.Ok(submission);
    }
});

//Nộp bài tập
app.MapPost("/api/assignments/{assignmentId:int}/submissions",(int assignmentId, CreateSubmissionRequest request, IHubContext<SubmissionHub> hubContext) =>
{
    var assignment = assignments.FirstOrDefault(item => item.Id == assignmentId);
    if(assignment is null)
    {
        return Results.NotFound(new ApiError("ASSIGNMENT_NOT_FOUND","Khong tim thay bai tap"));
    }

    if (!assignment.IsActive)
    {
        return Results.BadRequest(new ApiError("ASSIGNMENT_NOT_ACTIVE","Bai tap da het han nop"));
    }

    if(string.IsNullOrWhiteSpace(request.StudentName) || string.IsNullOrWhiteSpace(request.RepositoryUrl))
    {
        return Results.BadRequest(new ApiError("INVALID_REQUEST","Thieu ma sinh vien hoac duong dan repo"));
    }

    var newSubmission = new SubmissionDto
    (
        Id = Guid.NewGuid(),
        AssignmentId = assignmentId,
        StudentName = request.StudentName,
        RepositoryUrl = request.RepositoryUrl,
        Status = "Submitted",
        SubmittedAt = DateTime.UtcNow,
        ReceivedAt = DateTime.UtcNow
    );

    lock (submissionLock)
    {
        submission.Add(newSubmission);
    }

    _=SimulateSubmissionProcessing(newSubmission, hubContext);

    return Results.Created($"/api/submissions/{newSubmission.Id}", newSubmission);
});
app.MapHub<SubmissionHub>("/hubs/submissions");

app.Run();
