var builder = DistributedApplication.CreateBuilder(args);

var useMongoDb = bool.TryParse(
    builder.Configuration["WitsmlExplorer:UseMongoDb"],
    out var useMongoDbParsed) && useMongoDbParsed;

var frontend = builder.AddViteApp("frontend", "../WitsmlExplorer.Frontend")
    .WithHttpEndpoint(port: 3000)
    .WithYarn(install: false);

var api = builder.AddDotnetProject("api", "../WitsmlExplorer.Api/WitsmlExplorer.Api.csproj");

if (useMongoDb)
{
    const string mongoDbName = "witsmlexplorer";

    var mongo = builder.AddMongoDB("mongo")
        .WithDataVolume(name: "witsmlexplorer-mongo-data");
    var mongoDatabase = mongo.AddDatabase(mongoDbName);

    api = api
        .WithReference(mongoDatabase)
        .WithEnvironment("MongoDb__ConnectionString", mongoDatabase.Resource.ConnectionStringExpression)
        .WithEnvironment("MongoDb__Name", mongoDbName)
        .WaitFor(mongoDatabase);
}
else
{
    api = api.WithEnvironment("LiteDb__Name", "witsml-explorer-db.db");
}

var allowedOrigin = builder.Configuration["WitsmlExplorer:AllowedOrigin"]
    ?? "http://localhost:3000";

api = api
    .WithEnvironment("AllowedOrigin", allowedOrigin)
    .WithEnvironment("enableHttp", "true")
    .WithExternalHttpEndpoints();

frontend
    .WithReference(api)
    .WithEnvironment("VITE_WITSMLEXPLORER_API_URL", api.GetEndpoint("http"))
    .WaitFor(api);

builder.Build().Run();
