using Microsoft.EntityFrameworkCore;
using WebStore.DAL.EF;
using WebStore.Services.Configuration.Profiles;
using WebStore.Services.Interfaces;
using WebStore.Services.ConcreteServices;

var builder = WebApplication.CreateBuilder(args);

// API + Swagger
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// EF Core (LocalDB + lazy loading)
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseLazyLoadingProxies()
           .UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"))
);

// AutoMapper + serwisy
builder.Services.AddAutoMapper(typeof(MainProfile));
builder.Services.AddScoped<IAddressService, AddressService>();
builder.Services.AddScoped<IStoreService, StoreService>();
builder.Services.AddScoped<IOrderService, OrderService>();
builder.Services.AddScoped<IInvoiceService, InvoiceService>();
builder.Services.AddScoped<IProductService, ProductService>();

// 🔸 WAŻNE: zarejestruj pliki SPA (ścieżka do builda Reacta)
builder.Services.AddSpaStaticFiles(cfg => { cfg.RootPath = "ClientApp/build"; });

var app = builder.Build();

// DEV: Swagger
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
else
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

// Jeśli HTTPS jeszcze przeszkadza, zakomentuj w DEV:
// app.UseHttpsRedirection();

app.UseStaticFiles();
app.UseSpaStaticFiles();

app.UseRouting();

app.MapControllers();

// Fallback do index.html z ClientApp/build
app.MapFallbackToFile("index.html");

app.Run();
