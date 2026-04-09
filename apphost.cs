#:package Aspire.Hosting.Azure.CosmosDB@13.2.2
#:sdk Aspire.AppHost.Sdk@13.2.2
#:project .\RefExprRepro.ServiceDefaults

var builder = DistributedApplication.CreateBuilder(args);

var cosmosdb = builder.AddAzureCosmosDB("cosmosdb")
    .RunAsEmulator();

cosmosdb.AddCosmosDatabase("mydb").AddContainer("mycontainer", "/id");

var cosmosMcp = builder.AddContainer("cosmos-mcp-toolkit", "cosmos-mcp-toolkit:latest") // doesn't matter that this doesn't exist for the purposes of repro
    .WithEnvironment("COSMOS_ENDPOINT", ReferenceExpression.Create($"{cosmosdb.GetEndpoint("https").Property(EndpointProperty.Url)}"));

builder.Build().Run();
