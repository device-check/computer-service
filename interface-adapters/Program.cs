using dependency_injection;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddExceptionHandlerConfig();

builder.Services.AddApplicationLayerDependencies();

builder.Services.AddInfrastructureLayerDependencies(builder.Configuration);

builder.Services.AddSwaggerConfiguration();

builder.Services.AddApiVersioningConfiguration();

var app = builder.Build();

app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    //app.UseDeveloperExceptionPage();
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.MapControllers();
await app.RunAsync();
