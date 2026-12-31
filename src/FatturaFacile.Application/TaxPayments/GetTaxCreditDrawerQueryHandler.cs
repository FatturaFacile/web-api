// <copyright file="GetTaxCreditDrawerQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using AutoMapper;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.TaxPayments;
using MediatR;

namespace FatturaFacile.Application.TaxPayments;

/// <summary>Handles <see cref="GetTaxCreditDrawerQuery"/>.</summary>
/// <param name="credits">The credits.</param>
/// <param name="mapper">The mapper.</param>
/// <param name="time">The clock.</param>
public sealed class GetTaxCreditDrawerQueryHandler(IRepository<TaxCredit> credits, IMapper mapper, TimeProvider time)
    : IRequestHandler<GetTaxCreditDrawerQuery, TaxCreditDrawerDto>
{
    /// <inheritdoc/>
    public Task<TaxCreditDrawerDto> Handle(GetTaxCreditDrawerQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<TaxCreditDrawerDto> HandleCoreAsync(GetTaxCreditDrawerQuery request, CancellationToken cancellationToken)
    {
        var day = string.IsNullOrEmpty(request.On)
            ? DateOnly.FromDateTime(time.GetUtcNow().UtcDateTime)
            : DateOnly.ParseExact(request.On, "yyyy-MM-dd", CultureInfo.InvariantCulture);
        var rows = await credits.ListAsync(c => (c.AvailableFrom == null || c.AvailableFrom <= day) && (c.ExpiresOn == null || c.ExpiresOn >= day), cancellationToken).ConfigureAwait(false);
        var original = rows.Sum(c => c.OriginalAmount);
        var used = rows.Sum(c => c.UsedAmount);
        return new TaxCreditDrawerDto(
            [.. rows.OrderBy(c => c.CreditYear).ThenBy(c => c.TaxCode, StringComparer.Ordinal).Select(mapper.Map<TaxCreditDto>)],
            new TaxCreditTotalsDto(original, used, original - used));
    }
}
