var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

//Danh sách các sản phẩm mẫu
var products = new List<ProductDto>
{
    new(1, "Vot cau long","Dung de choi the thao", 150000),
    new(2, "Giay danh cau", "Dung de xo vao chan roi di danh cau", 160000),
    new(3, "Qua cau long", "Dung de danh cau long",130000)
};

//Đăng ký endpoint HTTP GET
app.MapGet("/",()=>Results.Ok(new{
    service = "Catalog.Api",
    status = "running"
}));

//Endpoint lấy danh sách sản phẩm
app.MapGet("/api/products",() => Results.Ok(products));

//Lấy chi tiết một sản phẩm
app.MapGet("/api/products/{id:int}",(int id) =>{
    var product = products.FirstOrDefault(item => item.Id == id);

    return product is null
    ? Results.NotFound(new ApiError("PRODUCT_NOT_FOUND","Khong thay hang can tim"))
    : Results.Ok(product);
});

//Endpoint tạo một lượt Post
app.MapPost("/api/products/{id:int}",(int id, CreateProductRequest request)=>{
    var product = products.FirstOrDefault(item => item.Id==id);
    if (product is null){
        return Results.NotFound(new ApiError("PRODUCT_NOT_FOUND","Khong tim thay san pham"));
    }

    if(string.IsNullOrWhiteSpace(request.Name) || request.Price <= 0){
        return Results.BadRequest(new ApiError("INVALID_PRODUCT","Thong tin khong hop le"));
    }

    var newProduct = new ProductDto(
        Id: products.Count() > 0 ? products.Count()+1 : 1,
        Name: request.Name.Trim(),
        Description: request.Description.Trim() ?? string.Empty,
        Price: request.Price
    );

    //Thêm dữ liệu vào danh sách
    products.Add(newProduct);

    //Trả về kết quả là mã 201
    return Results.Created($"/api/products/{newProduct.Id}",newProduct);

});

app.Run();

record ProductDto(
    int Id,
    string Name,
    string Description,
    decimal Price
);

record CreateProductRequest(
    string Name,
    string Description,
    decimal Price
);

record ApiError(
    string Code,
    string Message
);