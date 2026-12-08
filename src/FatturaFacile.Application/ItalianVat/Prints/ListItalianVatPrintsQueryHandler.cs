// <copyright file="ListItalianVatPrintsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.ItalianVat;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ItalianVat.Prints;

/// <summary>
/// Handles <see cref="ListItalianVatPrintsQuery"/>: newest year first, then by first page.
/// </summary>
/// <param name="prints">The print repository.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListItalianVatPrintsQueryHandler(IRepository<ItalianVatRegisterPrint> prints, IMapper mapper)
    : IRequestHandler<ListItalianVatPrintsQuery, IReadOnlyList<ItalianVatRegisterPrintDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<ItalianVatRegisterPrintDto>> Handle(ListItalianVatPrintsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<ItalianVatRegisterPrintDto>> HandleCoreAsync(ListItalianVatPrintsQuery query, CancellationToken cancellationToken)
    {
        var sectionId = query.SectionId;
        var year = query.Year;
        var found = await prints
            .ListAsync(p => (sectionId == null || p.SectionId == sectionId) && (year == null || p.Year == year), cancellationToken)
            .ConfigureAwait(false);
        return [.. found.OrderByDescending(p => p.Year).ThenBy(p => p.PageFrom).Select(mapper.Map<ItalianVatRegisterPrintDto>)];
    }
}
