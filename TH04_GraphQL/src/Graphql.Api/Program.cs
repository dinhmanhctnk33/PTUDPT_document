using System.Text.RegularExpressions;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

// Kho dữ liệu bài tập mẫu lưu trong bộ nhớ RAM
var assignments = new List<Assignment>
{
    new(
        Id: 1,
        Title: "Bai tap REST API",
        Description: "Xay dung API quan ly bai tap va luot nop.",
        DueDate: new DateOnly(2026, 3, 15),
        IsOpen: true,
        Submissions:
        [
            new Submission("SV001", "received"),
            new Submission("SV002", "graded")
        ]),
    new(
        Id: 2,
        Title: "Bai tap SignalR",
        Description: "Nhan thong bao trang thai bai nop theo thoi gian thuc.",
        DueDate: new DateOnly(2026, 3, 22),
        IsOpen: true,
        Submissions:
        [
            new Submission("SV001", "processing")
        ]),
    new(
        Id: 3,
        Title: "Bai tap GraphQL",
        Description: "Truy van dung cac truong ma man hinh can hien thi.",
        DueDate: new DateOnly(2026, 3, 29),
        IsOpen: false,
        Submissions: [])
};

// Khởi tạo bộ thực thi truy vấn một lần với danh sách bài tập
var executor = new SimpleGraphqlExecutor(assignments);

// Điểm cuối kiểm tra dịch vụ
app.MapGet("/", () => Results.Ok(new
{
    service = "Submission.GraphqlApi",
    graphqlEndpoint = "/graphql"
}));

// Điểm cuối GraphQL duy nhất nhận POST /graphql
app.MapPost("/graphql", (GraphqlRequest request) =>
{
    var response = executor.Execute(request.Query);
    return response.HasErrors
        ? Results.BadRequest(response)
        : Results.Ok(response);
});

app.Run();

// Các kiểu dữ liệu (record) dùng trong Server
record GraphqlRequest(string Query);

record Assignment(
    int Id,
    string Title,
    string Description,
    DateOnly DueDate,
    bool IsOpen,
    List<Submission> Submissions);

record Submission(
    string StudentCode,
    string Status);

// Bộ thực thi truy vấn chọn trường tối giản
sealed class SimpleGraphqlExecutor
{
    // Danh sách trường hợp lệ đóng vai trò hợp đồng lược đồ rút gọn
    private static readonly string[] SupportedAssignmentFields =
    [
        "id",
        "title",
        "description",
        "dueDate",
        "isOpen",
        "submissionCount"
    ];

    private readonly IReadOnlyList<Assignment> assignments;

    public SimpleGraphqlExecutor(IReadOnlyList<Assignment> assignments)
    {
        this.assignments = assignments;
    }

    // Hàm điều phối 3 bước: Kiểm tra & tách trường -> Kiểm tra hợp đồng -> Dựng JSON
    public GraphqlResponse Execute(string? query)
    {
        if (string.IsNullOrWhiteSpace(query))
        {
            return GraphqlResponse.FromError("Truy van GraphQL khong duoc rong.");
        }

        var requestedFields = ParseAssignmentFields(query);
        if (requestedFields.Count == 0)
        {
            return GraphqlResponse.FromError(
                "Truy van can co dang: query { assignments { id title } }.");
        }

        var unsupportedFields = requestedFields
            .Except(SupportedAssignmentFields, StringComparer.Ordinal)
            .ToArray();

        if (unsupportedFields.Length > 0)
        {
            return GraphqlResponse.FromError(
                $"Truong khong ho tro: {string.Join(", ", unsupportedFields)}.");
        }

        var result = assignments
            .Select(assignment => ShapeAssignment(assignment, requestedFields))
            .ToArray();

        return GraphqlResponse.FromData(new Dictionary<string, object?>
        {
            ["assignments"] = result
        });
    }

    // Tách danh sách tên trường nằm trong khối assignments { ... }
    private static IReadOnlyList<string> ParseAssignmentFields(string query)
    {
        var normalized = Regex.Replace(query, @"\s+", " ");
        var match = Regex.Match(
            normalized,
            @"assignments\s*\{\s*(?<fields>[A-Za-z\s]+?)\s*\}",
            RegexOptions.IgnoreCase);

        if (!match.Success)
        {
            return [];
        }

        return match.Groups["fields"].Value
            .Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Distinct(StringComparer.Ordinal)
            .ToArray();
    }

    // Chỉ gán đúng các trường Client yêu cầu vào đối tượng kết quả
    private static Dictionary<string, object?> ShapeAssignment(
        Assignment assignment,
        IReadOnlyList<string> requestedFields)
    {
        var shaped = new Dictionary<string, object?>();

        foreach (var field in requestedFields)
        {
            shaped[field] = field switch
            {
                "id" => assignment.Id,
                "title" => assignment.Title,
                "description" => assignment.Description,
                "dueDate" => assignment.DueDate.ToString("yyyy-MM-dd"),
                "isOpen" => assignment.IsOpen,
                "submissionCount" => assignment.Submissions.Count,
                _ => null
            };
        }

        return shaped;
    }
}

// Khuôn phản hồi chuẩn gồm Data và Errors
sealed record GraphqlResponse(
    Dictionary<string, object?>? Data,
    string[]? Errors)
{
    public bool HasErrors => Errors is { Length: > 0 };

    public static GraphqlResponse FromData(Dictionary<string, object?> data)
    {
        return new GraphqlResponse(data, null);
    }

    public static GraphqlResponse FromError(string message)
    {
        return new GraphqlResponse(null, [message]);
    }
}
