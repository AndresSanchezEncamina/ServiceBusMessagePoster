using Azure.Messaging.ServiceBus;
using Azure.Storage.Blobs;
using ServiceBusMessagePoster.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();

// Add Azure Blob Storage
var blobConnectionString = builder.Configuration.GetConnectionString("BlobStorage") 
    ?? throw new InvalidOperationException("Connection string 'BlobStorage' not found.");
var containerName = builder.Configuration["StorageOptions:ContainerName"] 
    ?? throw new InvalidOperationException("Configuration 'StorageOptions:ContainerName' not found.");

var blobServiceClient = new BlobServiceClient(blobConnectionString);
var containerClient = blobServiceClient.GetBlobContainerClient(containerName);

builder.Services.AddSingleton(containerClient);
builder.Services.AddScoped<IBlobStorageService, BlobStorageService>();

// Add Azure Service Bus
var serviceBusConnectionString = builder.Configuration.GetConnectionString("ServiceBus")
    ?? throw new InvalidOperationException("Connection string 'ServiceBus' not found.");

var serviceBusClient = new ServiceBusClient(serviceBusConnectionString);
builder.Services.AddSingleton(serviceBusClient);
builder.Services.AddScoped<IServiceBusService, ServiceBusService>();

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
