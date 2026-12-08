// <copyright file="GetItalianVatProRataQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ItalianVat;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ItalianVat.Deduction;

/// <summary>
/// Reads the pro-rata.
/// </summary>
/// <param name="rates">The ItalianVatProRataRate repository.</param>
/// <param name="provider">The provider.</param>
public sealed class GetItalianVatProRataQueryHandler(IRepository<ItalianVatProRataRate> rates, ItalianVatProRataProvider provider)
    : IRequestHandler<GetItalianVatProRataQuery, ItalianVatProRataDto>
{
    /// <inheritdoc />
    public Task<ItalianVatProRataDto> Handle(GetItalianVatProRataQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ItalianVatProRataDto> HandleCoreAsync(GetItalianVatProRataQuery query, CancellationToken cancellationToken)
    {
        var year = query.Year;
        var found = await rates.ListAsync(r => r.Year == year, cancellationToken).ConfigureAwait(false);
        var percentage = await provider.PercentageForAsync(year, cancellationToken).ConfigureAwait(false);
        return new ItalianVatProRataDto(found.Count == 0 ? null : ItalianVatProRataRateDto.From(found[0]), percentage);
    }
}
