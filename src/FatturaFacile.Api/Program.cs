// <copyright file="Program.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Api.Hosting;
using FatturaFacile.Infrastructure;

var builder = WebApplication.CreateBuilder(args);
builder.AddApiHost();

await using var app = builder.Build();
app.UseApiPipeline();

await app.Services.InitializeDatabaseAsync().ConfigureAwait(false);
await app.RunAsync().ConfigureAwait(false);
