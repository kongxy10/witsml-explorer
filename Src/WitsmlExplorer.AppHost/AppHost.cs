var builder = DistributedApplication.CreateBuilder(args);

var mongoDbName = "witsmlexplorer";

var mongo = builder.AddMongoDB("mongo")
    .WithDataVolume(name: "witsmlexplorer-mongo-data");
var mongoDatabase = mongo.AddDatabase(mongoDbName);

var frontend = builder.AddViteApp("frontend", "../WitsmlExplorer.Frontend")
    .WithHttpEndpoint(port: 3000)
    .WithYarn(install: false);

var api = builder.AddDotnetProject("api", "../WitsmlExplorer.Api/WitsmlExplorer.Api.csproj")
    .WithReference(mongoDatabase)
    .WithEnvironment("MongoDb__ConnectionString", mongoDatabase.Resource.ConnectionStringExpression)
    .WithEnvironment("MongoDb__Name", mongoDbName)
    .WithEnvironment("AllowedOrigin", frontend.GetEndpoint("http"))
    .WaitFor(mongo)
    .WithExternalHttpEndpoints();

frontend
    .WithReference(api)
    .WithEnvironment("VITE_WITSMLEXPLORER_API_URL", api.GetEndpoint("http"))
    .WaitFor(api);

builder.Build().Run();
