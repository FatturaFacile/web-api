// <copyright file="Program.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Reflection;
using FatturaFacile.Api.Hosting;
using FatturaFacile.Infrastructure;

var builder = WebApplication.CreateBuilder(args);
builder.AddApiHost();

await using var app = builder.Build();
app.UseApiPipeline();

// The build-time OpenAPI generator (Microsoft.Extensions.ApiDescription.Server) boots the host only to read the API description:
// it must not touch a database.
if (!string.Equals(Assembly.GetEntryAssembly()?.GetName().Name, "GetDocument.Insider", StringComparison.Ordinal))
{
    await app.Services.InitializeDatabaseAsync().ConfigureAwait(false);
}

await app.RunAsync().ConfigureAwait(false);
