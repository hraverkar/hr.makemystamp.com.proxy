using Yarp.ReverseProxy.Transforms;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddReverseProxy()
    .LoadFromConfig(builder.Configuration.GetSection("ReverseProxy"))
    .AddTransforms(buildContext =>
    {
        buildContext.AddRequestHeader("X-ApiKey", "Agile", append: false);
    });

var app = builder.Build();
app.UseHttpsRedirection();
app.MapReverseProxy();
app.Run();
