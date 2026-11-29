var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

var supplies =  new List<SupplyDto>
{
    new (1, "Apples", false),
    new (2, "Bananas", true),
};

app.MapGet("/", () => Results.Ok(new
{
    service = "InventoryBoard.Api",
    status = "running"
}));

app.MapGet("/api/supplies", () => Results.Ok(supplies));


app.MapGet("/api/supplies/{id:int}", (int id) =>
{
    var supply = supplies.FirstOrDefault(item => item.Id == id);
    return supply is not null ? Results.Ok(supply) : Results.NotFound(new ApiError("SUPPLY_NOT_FOUND","Khong tim thay vat tu ban can"));
});

app.MapPost("/api/supplies/{id:int}",(int id, CreateSupplyRequest request) =>
{
    var supply = supplies.FirstOrDefault(item => item.Id == id);
    if(supply is null)
    {
        return Results.NotFound(new ApiError("SUPPLY_NOT_FOUND","Khong tim thay vat tu ban can"));
    }

    if (string.IsNullOrEmpty(request.Name))
    {
        return Results.BadRequest(new ApiError("SUPPLY_NAME_REQUIRED","Ten vat tu khong de trong"));
    }

    var newSupply = new SupplyDto(
        Id: supplies.Count()>0 ? supplies>count() + 1 : 1,
        Name: request.Name.Trim(),
        isPurchased: false
    );
    supplies.Add(newSupply);
    return Results.Created($"/api/supplies/{newSupply.Id}",newSupply);
});
app.Run();

record SupplyDto(
    int Id,
    string Name,
    bool isPurchased
);

record CreateSupplyRequest(
    string Name,
    bool isPurchased
);

record ApiError(
    string Code,
    string Message
);


