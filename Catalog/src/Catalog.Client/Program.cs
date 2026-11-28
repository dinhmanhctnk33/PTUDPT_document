//Khai báo thư viện
using System.Net;
using System.Net.Http.Json;

//Cấu hình địa chỉ API
var apiBaseUrl = args.Length > 0 ? args[0] : "http://localhost:5000";

//Khởi tạo HttpClient
using var http = new HttpClient{BaseAddress = new Uri(apiBaseUrl)};

//Yêu cầu lấy danh sách sản phẩm từ server
var products = await http.GetFromJsonAsync<List<ProductDto>>("/api/products");

//In danh sách
Console.WriteLine("Danh sach san pham dang ban:");
foreach(var product in products ?? []){
    Console.WriteLine($"-{product.Id}:{product.Name}:{product.Description}:{product.Price}");
}

//Chọn sản phẩm - nếu không có danh sách mặc định chọn mã 1
var selectId = products?.FirstOrDefault()?.Id ?? 1;

//Tạo DTO yêu cầu
var createRequest = new CreateProductRequest(
    Name: "Tui vot cau long",
    Description: "Tui dung de dung vot",
    Price: 1450000
);

//Gửi yêu cầu tạo một lượt đăng sản phẩm
var createResponse = await http.PostAsJsonAsync(
    $"api/products",createRequest
);

//Kiểm tra mã trạng thái HTTP
if(createResponse.StatusCode != HttpStatusCode.Created){
    await PrintApiErrorAsync(createResponse);
    return;
}

//Lấy thông tin lượt nộp vừa tạo
var createdProduct = await createResponse.Content.ReadFromJsonAsync<ProductDto>();

Console.WriteLine();
Console.WriteLine($"Da tao luot nop: {createdProduct?.Id}");
Console.WriteLine($"Trang thai ban dau: {createdProduct?.Name}");

//Đọc lại
var detail =  await http.GetFromJsonAsync<ProductDto>($"/api/products/{createdProduct?.Id}");
Console.WriteLine($"Doc lai luot nop:{detail.Id}-{detail.Name}-{detail.Description}-{detail.Price}");

//Gửi một request không hợp lệ
var invalidResponse = await http.PostAsJsonAsync(
    $"/api/products/{selectId}",
    new CreateProductRequest(Name: "", Description:"", Price: -10000)
);

Console.WriteLine();
Console.WriteLine($"Thu gui request loi: {(int)invalidResponse.StatusCode} {invalidResponse.StatusCode}");

//Hàm xử lý các phản hồi HTTP lỗi
await PrintApiErrorAsync(invalidResponse);

static async Task PrintApiErrorAsync(HttpResponseMessage response){
    if(response.IsSuccessStatusCode){
        return;
    }
    var error = await response.Content.ReadFromJsonAsync<ApiError>();
    Console.WriteLine($"{error?.Code}:{error?.Message}");
}

record ProductDto(
    int Id,
    string Name,
    string Description,
    decimal Price
);

record ApiError(
    string Code,
    string Message
);

record CreateProductRequest(
    string Name,
    string Description,
    decimal Price
);
