using System.Net.Http.Json;
using System.Text.Json;

// Lấy địa chỉ Server từ tham số dòng lệnh; mặc định là http://localhost:5000
var apiBaseUrl = args.Length > 0 ? args[0].TrimEnd('/') : "http://localhost:5000";

using var http = new HttpClient
{
    BaseAddress = new Uri(apiBaseUrl)
};

// Truy vấn 1: Gọn nhẹ cho danh sách bài tập (3 trường)
var compactQuery = """
    query {
      assignments {
        id
        title
        isOpen
      }
    }
    """;

// Truy vấn 2: Đầy đủ hơn cho bảng điều khiển giảng viên (4 trường)
var dashboardQuery = """
    query {
      assignments {
        id
        title
        dueDate
        submissionCount
      }
    }
    """;

// Truy vấn 3: Thử nghiệm hỏi trường không có trong danh sách hỗ trợ
var invalidQuery = """
    query {
      assignments {
        id
        secretNote
      }
    }
    """;

// Lần lượt gửi 3 truy vấn tới cùng một điểm cuối /graphql và quan sát kết quả
await SendGraphqlQueryAsync(http, "1. Truy van gon cho danh sach bai tap", compactQuery);
await SendGraphqlQueryAsync(http, "2. Truy van cho bang dieu khien giang vien", dashboardQuery);
await SendGraphqlQueryAsync(http, "3. Thu nghiem truy van truong khong ho tro", invalidQuery);

// Hàm dùng chung để gửi truy vấn POST /graphql, bắt lỗi và in JSON kết quả
static async Task SendGraphqlQueryAsync(
    HttpClient http,
    string title,
    string query)
{
    Console.WriteLine();
    Console.WriteLine(title);
    Console.WriteLine(new string('-', title.Length));
    Console.WriteLine(query);

    var response = await http.PostAsJsonAsync("/graphql", new GraphqlRequest(query));
    var body = await response.Content.ReadFromJsonAsync<GraphqlResponse>();

    if (!response.IsSuccessStatusCode)
    {
        Console.WriteLine($"Loi {(int)response.StatusCode}: {string.Join(", ", body?.Errors ?? [])}");
        return;
    }

    var formattedJson = JsonSerializer.Serialize(
        body?.Data,
        new JsonSerializerOptions { WriteIndented = true });

    Console.WriteLine(formattedJson);
}

// Khuôn dữ liệu gửi đi và đón phản hồi động từ Server
record GraphqlRequest(string Query);

record GraphqlResponse(
    JsonElement? Data,
    string[]? Errors);
