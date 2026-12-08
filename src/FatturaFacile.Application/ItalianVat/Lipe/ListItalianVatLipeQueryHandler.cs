// <copyright file="ListItalianVatLipeQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ItalianVat;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ItalianVat.Lipe;

/// <summary>
/// Lists the communications.
/// </summary>
/// <param name="communications">The ItalianVatLipeCommunication repository.</param>
public sealed class ListItalianVatLipeQueryHandler(IRepository<ItalianVatLipeCommunication> communications)
    : IRequestHandler<ListItalianVatLipeQuery, IReadOnlyList<ItalianVatLipeDto>>
{
    /// <inheritdoc />
    public Task<IReadOnlyList<ItalianVatLipeDto>> Handle(ListItalianVatLipeQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<ItalianVatLipeDto>> HandleCoreAsync(ListItalianVatLipeQuery query, CancellationToken cancellationToken)
    {
        var year = query.Year;
        var found = await communications.ListAsync(c => year == null || c.Year == year, cancellationToken).ConfigureAwait(false);
        return [.. found.OrderByDescending(c => c.Year).ThenByDescending(c => c.Quarter).Select(ItalianVatLipePresenter.Present)];
    }
}
