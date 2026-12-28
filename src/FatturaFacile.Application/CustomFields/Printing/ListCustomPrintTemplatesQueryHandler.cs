// <copyright file="ListCustomPrintTemplatesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.CustomFields;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.CustomFields.Printing;

/// <summary>Handles <see cref="ListCustomPrintTemplatesQuery"/>.</summary>
/// <param name="repository">The repository.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListCustomPrintTemplatesQueryHandler(
    IRepository<CustomPrintTemplate> repository,
    IMapper mapper) : IRequestHandler<ListCustomPrintTemplatesQuery, IReadOnlyList<PrintTemplateDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<PrintTemplateDto>> Handle(ListCustomPrintTemplatesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static bool Matches(string? wanted, string? actual) =>
        string.IsNullOrEmpty(wanted) || string.Equals(wanted, actual, StringComparison.Ordinal);

    private async Task<IReadOnlyList<PrintTemplateDto>> HandleCoreAsync(ListCustomPrintTemplatesQuery request, CancellationToken cancellationToken)
    {
        var rows = await repository.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false);
        var matching = rows.Where(t => Matches(request.DocumentType, t.DocumentType)
            && Matches(request.Language, t.Language)
            && Matches(request.Brand, t.Brand)
            && Matches(request.ProductLine, t.ProductLine));
        return matching
            .OrderBy(t => t.DocumentType, StringComparer.Ordinal)
            .ThenByDescending(t => t.IsDefault)
            .ThenBy(t => t.Name, StringComparer.OrdinalIgnoreCase)
            .ThenBy(t => t.Id)
            .Select(t => PrintTemplateDtos.Of(mapper, t, full: false))
            .ToList();
    }
}
