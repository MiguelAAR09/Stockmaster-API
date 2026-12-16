using System.Text;
using StockMaster.Infraestructure;
using StockMaster.Application.CasosDeUso.Autenticacion;
using StockMaster.Application.CasosDeUso.Productos;
using StockMaster.Application.CasosDeUso.Pedidos;
using StockMaster.Application.CasosDeUso.Alertas;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;

var builder = WebApplication.CreateBuilder(args);

// Registro de dependencias - Inyección de servicios de infraestructura
builder.Services.AddInfraestructureServices(builder.Configuration);

// Casos de uso - Autenticación
builder.Services.AddScoped<RegistrarClienteUseCase>();
builder.Services.AddScoped<RegistrarAdministradorUseCase>();
builder.Services.AddScoped<LoginUseCase>();

// Casos de uso - Productos
builder.Services.AddScoped<CrearProductoUseCase>();
builder.Services.AddScoped<ConsultarProductosUseCase>();
builder.Services.AddScoped<ConsultarProductoPorIdUseCase>();
builder.Services.AddScoped<EditarDetalleProductoUseCase>();
builder.Services.AddScoped<EditarStockUseCase>();
builder.Services.AddScoped<DesactivarProductoUseCase>();

// Casos de uso - Pedidos
builder.Services.AddScoped<CrearPedidoUseCase>();
builder.Services.AddScoped<ConsultarPedidosUseCase>();
builder.Services.AddScoped<ConsultarMisPedidosUseCase>();
builder.Services.AddScoped<ConsultarPedidoPorIdUseCase>();
builder.Services.AddScoped<ConsultarPedidosPorClienteUseCase>();

// Casos de uso - Alertas
builder.Services.AddScoped<ConsultarRegistroAlertasUseCase>();
builder.Services.AddScoped<ActualizarEstadoAlertasUseCase>();

// Controladores y Swagger
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    // Mismo nombre en la definición y en el requisito: así se enlazan ("Bearer")
    const string esquemaJwt = JwtBearerDefaults.AuthenticationScheme;

    // Declara que la API usa tokens JWT enviados en el header Authorization: Bearer <token>
    options.AddSecurityDefinition(esquemaJwt, new OpenApiSecurityScheme
    {
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        Description = "Pega solo el token JWT obtenido en /api/auth/login (sin el prefijo 'Bearer')."
    });

    // Aplica el esquema a los endpoints: Swagger UI envía el token en cada petición
    options.AddSecurityRequirement(documento => new OpenApiSecurityRequirement
    {
        [new OpenApiSecuritySchemeReference(esquemaJwt, documento)] = []
    });
});

// Errores no controlados (p. ej. la base de datos no responde) se devuelven como 500 en formato ProblemDetails
builder.Services.AddProblemDetails();

// Lectura de clave secreta JWT
var jwtKey = builder.Configuration["Jwt:Key"]
    ?? throw new InvalidOperationException("La clave secreta de JWT no está configurada.");

// Configuración de Autenticación JWT
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.RequireHttpsMetadata = false; // Cambiar a true en producción
    options.SaveToken = true;
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)),
        ValidateIssuer = true,
        ValidIssuer = builder.Configuration["Jwt:Issuer"],
        ValidateAudience = true,
        ValidAudience = builder.Configuration["Jwt:Audience"],
        ClockSkew = TimeSpan.Zero // Elimina el margen de tolerancia por defecto (5 min)
    };
});

var app = builder.Build();

app.UseExceptionHandler();
app.UseStatusCodePages();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();