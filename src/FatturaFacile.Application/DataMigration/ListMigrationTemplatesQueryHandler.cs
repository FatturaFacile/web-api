// <copyright file="ListMigrationTemplatesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.DataMigration;

/// <summary>Handles <see cref="ListMigrationTemplatesQuery"/>.</summary>
/// <param name="templates">The templates.</param>
public sealed class ListMigrationTemplatesQueryHandler(MigrationTemplateCatalog templates) : IRequestHandler<ListMigrationTemplatesQuery, IReadOnlyList<MigrationTemplateDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<MigrationTemplateDto>> Handle(ListMigrationTemplatesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return templates.ListAsync(request.SourceSystem, request.EntityType, cancellationToken);
    }
}
