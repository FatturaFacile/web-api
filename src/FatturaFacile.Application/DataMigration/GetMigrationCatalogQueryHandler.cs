// <copyright file="GetMigrationCatalogQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.DataMigration;

/// <summary>Handles <see cref="GetMigrationCatalogQuery"/>.</summary>
/// <param name="templates">The templates.</param>
public sealed class GetMigrationCatalogQueryHandler(MigrationTemplateCatalog templates) : IRequestHandler<GetMigrationCatalogQuery, MigrationCatalogDto>
{
    private static readonly string[] Locales = ["it-CH", "de-CH", "fr-CH", "en", "it-IT"];

    /// <inheritdoc/>
    public Task<MigrationCatalogDto> Handle(GetMigrationCatalogQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<MigrationCatalogDto> HandleCoreAsync(GetMigrationCatalogQuery request, CancellationToken cancellationToken) => new(
        [
            .. MigrationSources.All.Select(s => new MigrationConnectorDto(
                s.Code,
                $"dataMigration.connector.{s.Code}.name",
                $"dataMigration.connector.{s.Code}.description",
                s.Jurisdiction,
                s.DefaultCurrency,
                s.Extensions,
                s.DefaultEntities,
                s.Transformations())),
        ],
        [
            .. MigrationEntities.All.Select(e => new MigrationEntitySchemaDto(
                e,
                "dataMigration.entity." + e,
                [.. MigrationSchema.Of(e).Select(f => new MigrationFieldDto(f.Field, f.Required, System.Text.Json.JsonNamingPolicy.SnakeCaseLower.ConvertName(f.Type.ToString()), f.Sample, "dataMigration.field." + f.Field))])),
        ],
        await templates.ListAsync(request.SourceSystem, request.EntityType, cancellationToken).ConfigureAwait(false),
        Locales);
}
