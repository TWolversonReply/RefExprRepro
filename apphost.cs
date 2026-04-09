#:package Aspire.Hosting.Azure.CosmosDB@13.2.2
#:sdk Aspire.AppHost.Sdk@13.2.2
#:project .\RefExprRepro.Web

var builder = DistributedApplication.CreateBuilder(args);

var cosmosdb = builder.AddAzureCosmosDB("cosmosdb")
    .RunAsEmulator();

cosmosdb.AddCosmosDatabase("mydb").AddContainer("mycontainer", "/id");

var web = builder.AddProject<Projects.RefExprRepro_Web>("web")
    .WithEnvironment("COSMOS_ENDPOINT", ReferenceExpression.Create($"{cosmosdb.GetEndpoint("https").Property(EndpointProperty.Url)}"));

builder.Build().Run();
