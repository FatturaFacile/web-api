// <copyright file="Program.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Api.Documentation;
using FatturaFacile.Api.Hosting;
using FatturaFacile.Infrastructure;
using FatturaFacile.Infrastructure.Outbox;
using FatturaFacile.Infrastructure.Persistence.Seeding;

// Build-time export of the seeded UI dictionaries (docs/i18n/{it,en,de,fr}.json, read by the Angular specs): nothing is hosted.
if (args is ["--export-i18n", var exportDirectory])
{
    _ = SeededDictionaryExporter.Export(exportDirectory);
    return 0;
}

// Build-time normalization of the exported OpenAPI document (same text on every operating system): nothing is hosted.
if (args is ["--normalize-openapi", var documentPath])
{
    OpenApiDocumentNewlines.NormalizeFile(documentPath);
    return 0;
}

// CI gate of the event catalog: compares the schemas with those of the base branch, nothing is hosted.
if (args is ["--check-event-schemas", var baseDirectory, var currentDirectory])
{
    var violations = EventSchemaGate.Check(baseDirectory, currentDirectory);
    foreach (var violation in violations)
    {
        await Console.Error.WriteLineAsync("event.schema.breaking: " + violation).ConfigureAwait(false);
    }

    return violations.Count == 0 ? 0 : 1;
}

var builder = WebApplication.CreateBuilder(args);
builder.AddApiHost();

await using var app = builder.Build();
app.UseApiPipeline();

// The build-time OpenAPI generator must not touch a database.
if (!BuildTimeHost.IsDocumentGeneration)
{
    await app.Services.InitializeDatabaseAsync(app.Lifetime.ApplicationStopping).ConfigureAwait(false);
}

await app.RunAsync().ConfigureAwait(false);

return 0;
