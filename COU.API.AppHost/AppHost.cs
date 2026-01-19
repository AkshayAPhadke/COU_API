var builder = DistributedApplication.CreateBuilder(args);

builder.AddProject<Projects.COU_API>("cou-api");

builder.AddProject<Projects.COU_Common_API>("cou-common-api");

builder.AddProject<Projects.CommonAPI>("commonapi");

builder.AddProject<Projects.BillerAPI>("billerapi");

builder.AddProject<Projects.CustomAPI>("customapi");

builder.Build().Run();
