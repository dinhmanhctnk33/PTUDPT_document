using Microsoft.AspNetCore.SignalR;
var builder = WebApplication.CreateBuilder(args);
//Đăng ký dịch vụ SignalR để sử dụng trong ứng dụng
builder.Services.AddSignalR();
var app = builder.Build();

var supplies =  new List<SupplyItem>
{
    new (1, "May tron", false),
    new (2, "Binh nuoc", true),
};

app.MapGet("/", () => Results.Ok(new
{
    service = "InventoryBoard.Api",
    status = "running"
}));

//A1. GET danh sách tất cả vật tư
app.MapGet("/api/supplies", () => Results.Ok(supplies));

//A2. GET chi tiết vật tư theo kết quả tìm kiếm dựa trên id
app.MapGet("/api/supplies/{id:int}", (int id) =>
{
    var supply = supplies.FirstOrDefault(item => item.Id == id);
    return supply is not null ? Results.Ok(supply) : Results.NotFound(new ApiError("SUPPLY_NOT_FOUND","Khong tim thay vat tu ban can"));
});

//D1. PUT cập nhật trạng thái vật tư
app.MapPut("/api/supplies/{id:int}", async(int id, UpdateSupplyRequest request, IHubContext<SupplyHub> hubContext) =>
{
    var supply = supplies.FirstOrDefault(item => item.Id == id);
    if (supply is null)
    {
        return Results.NotFound(new ApiError("SUPPLY_NOT_FOUND","Khong tim thay vat tu ban can"));
    }

    supply = supply with { IsPurchased = request.IsPurchased };
    //D2. Gửi thông báo tới tất cả client đã kết nối tới hub SignalR về việc vật tư đã được cập nhật
    await hubContext.Clients.All.SendAsync("SupplyUpdated", supply);
    return Results.Ok(supply);
}
);

//A3. POST thêm mới vật tư
app.MapPost("/api/supplies", async (CreateSupplyRequest request, IHubContext<SupplyHub> hubContext) =>
{
    //A4. Kiểm tra dữ liệu nếu Name là null hoặc rỗng thì trả về lỗi 400
    if (string.IsNullOrWhiteSpace(request.Name))
    {
        return Results.BadRequest(new ApiError("SUPPLY_NAME_REQUIRED","Ten vat tu khong de trong"));
    }

    var newSupply = new SupplyItem(
        Id: supplies.Any() ? supplies.Max(item => item.Id) + 1 : 1,
        Name: request.Name.Trim(),
        IsPurchased: false
    );
    lock (supplies)
    {
        supplies.Add(newSupply);
    }
    //B2. Gửi thông báo tới tất cả client đã kết nối tới hub SignalR về việc vật tư mới được tạo
    await hubContext.Clients.All.SendAsync("SupplyCreated", newSupply);
    return Results.Created($"/api/supplies/{newSupply.Id}",newSupply);
});
//B1. Ánh xạ vào /hubs/supplies để client có thể kết nối tới hub bằng MapHub<SupplyHub>
app.MapHub<SupplyHub>("/hubs/supplies");
app.Run();

sealed class SupplyHub : Hub
{
    //Các phương thức của hub có thể được định nghĩa ở đây nếu cần thiết
}

record SupplyItem(
    int Id,
    string Name,
    bool IsPurchased
);

record CreateSupplyRequest(
    string Name
);

record UpdateSupplyRequest(
    bool IsPurchased
);

record ApiError(
    string Code,
    string Message
);


