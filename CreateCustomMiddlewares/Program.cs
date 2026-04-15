using CreateCustomMiddlewares;

var builder = WebApplication.CreateBuilder(args);
RequestDelegate Req(RequestDelegate req)
{
    return req;
}
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddHttpClient("name")
    .AddHttpMessageHandler<HttpClientMiddleware>()
    .AddHttpMessageHandler<HttpClientMiddleware>();
var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseMiddleware<CustomMiddleware>();
app.Use((request) =>
{
    // do something before request
    // no access to httpcontext
    return request;
});
app.Use(Req);

app.Use(async (httpContext, function) =>
{
    // do something before request
    await function();
    // do something after request

});
app.Run();

class CustomMiddleware
{
    private readonly RequestDelegate _next;

    public CustomMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        await _next(context);
    }
}

