//Khởi tạo kết nối từ phía client, đăng ký hàm lắng nghe và mở kết nối thời gian thực
using System.Net.Http.Json;
using Microsoft.AspNetCore.SignalR.Client;

var apiBaseUrl =args.Length > 0 ? args[0] : "http://localhost:5000";
using var httpClient = new HttpClient {BaseAddress = new Uri(apiBaseUrl)};

//Client: Nhận sự kiện đẩy về và hoàn tất TaskCompletionSource khi trạng thái của submission thay đổi, giúp client biết được kết quả chấm bài
var gradedTcs = new TaskCompletionSource<SubmissionStatusMessage>(
    TaskCreationOptions.RunContinuationsAsynchronously);

//Khởi tạo kết nối 
await using var connection = new HubConnectionBuilder()
    .WithUrl("https://localhost:5000/hubs/submissions")
    .WithAutomaticReconnect()
    .Build();

connection.On<SubmissionStatusMessage>("SubmissionStatusChanged", message =>
{
    Console.WriteLine($"[SignalR] Submission {message.SubmissionId} -> {message.Status} {message.UpdatedAt:O}");
    if(string.Equals(message.Status, "Graded", StringComparison.OrdinalIgnoreCase))
    {
        gradedTcs.TrySetResult(message);
    }
});

await connection.StartAsync();
Console.WriteLine($"[SignalR] Connected to {apiBaseUrl}/hubs/submissions");

var assignments = await httpClient.GetFromJsonAsync<List<AssignmentDto>>("/api/assignments") ?? [];
if(assignments.Count == 0)
{
    Console.WriteLine("Khong co bai tap nao");
    return;
}

var firstAssignment = assignments[0];
Console.WriteLine($"[REST] Selected assignment {firstAssignment.Id} - {firstAssignment.Title}");

var createRequest = new CreateSubmissionRequest("SV001","http://localhost:5000/repo/SV001");
var createResponse = await httpClient.PostAsJsonAsync($"/api/assignments/{firstAssignment.Id}/submissions", createRequest);
createResponse.EnsureSuccessStatusCode();

var createdSubmission = await createResponse.Content.ReadFromJsonAsync<SubmissionDto>()
?? throw new InvalidOperationException("Khong the doc du lieu submission moi tao");

Console.WriteLine($"[REST] Created submission {createdSubmission.Id} with status {createdSubmission.Status} at {createdSubmission.ReceivedAt:O}");

await connection.InvokeAsync("WatchSubmission", createdSubmission.Id.ToString());
Console.WriteLine($"[SignalR] Watching group submission {createdSubmission.Id} for status updates");

var finalPush = await gradedTcs.Task.WaitAsync(TimeSpan.FromSeconds(10));
Console.WriteLine($"[SignalR] Final submission status {finalPush.Status}");

var finalSubmission = await httpClient.GetFromJsonAsync<SubmissionDto>($"/api/submissions/{createdSubmission.Id}");
Console.WriteLine($"[REST] Final submission status {finalSubmission.Status}");

record AssignmentDto(
    int Id,
    string Title,
    string Description,
    bool isOpen
);

record CreateSubmissionRequest(
    string StudentId,
    string RepositoryUrl
);

record SubmissionDto(
    Guid Id,
    int AssignmentId,
    string StudentCode,
    string RepositoryUrl,
    string Status,
    DateTimeOffset ReceivedAt,
    DateTimeOffset UpdatedAt
);

record SubmissionStatusMessage(
    Guid SubmissionId,
    string Status,
    DateTimeOffset UpdatedAt
);