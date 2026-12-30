// <copyright file="ListTaxPaymentCodesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.TaxPayments;
using MediatR;

namespace FatturaFacile.Application.TaxPayments;

/// <summary>Handles <see cref="ListTaxPaymentCodesQuery"/>; a company code replaces the global one of the same section.</summary>
/// <param name="codes">The codes.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListTaxPaymentCodesQueryHandler(IRepository<TaxPaymentCode> codes, IMapper mapper)
    : IRequestHandler<ListTaxPaymentCodesQuery, IReadOnlyList<TaxPaymentCodeDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<TaxPaymentCodeDto>> Handle(ListTaxPaymentCodesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static bool Matches(TaxPaymentCode code, ListTaxPaymentCodesQuery request) =>
        IsSame(code.Section, request.Section)
        && IsSame(code.TaxGroup, request.Group)
        && (string.IsNullOrEmpty(request.Search) || code.Code.Contains(request.Search, StringComparison.OrdinalIgnoreCase));

    private static bool IsSame(string value, string? filter) => string.IsNullOrEmpty(filter) || string.Equals(value, filter, StringComparison.Ordinal);

    private async Task<IReadOnlyList<TaxPaymentCodeDto>> HandleCoreAsync(ListTaxPaymentCodesQuery request, CancellationToken cancellationToken)
    {
        var rows = await codes.ListAsync(c => c.IsActive, cancellationToken).ConfigureAwait(false);
        var effective = rows.GroupBy(c => (c.Section, c.Code)).Select(g => g.OrderBy(c => c.TenantId is null).First());
        var filtered = effective.Where(c => Matches(c, request));
        return [.. filtered.OrderBy(c => c.Section, StringComparer.Ordinal).ThenBy(c => c.Code, StringComparer.Ordinal).Select(mapper.Map<TaxPaymentCodeDto>)];
    }
}
