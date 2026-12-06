// <copyright file="PaymentTermProjection.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Catalog;

namespace FatturaFacile.Application.Catalog.PaymentTerms;

/// <summary>
/// Builds the response of a payment term together with its installments.
/// </summary>
public static class PaymentTermProjection
{
    /// <summary>
    /// Maps a payment term and its installments (ordered by sequence).
    /// </summary>
    /// <param name="mapper">The mapper.</param>
    /// <param name="term">The payment term.</param>
    /// <param name="installments">The installments of the term, in any order.</param>
    /// <returns>The response.</returns>
    public static PaymentTermDto Assemble(IMapper mapper, PaymentTerm term, IEnumerable<PaymentTermInstallment> installments)
    {
        ArgumentNullException.ThrowIfNull(mapper);
        ArgumentNullException.ThrowIfNull(term);
        ArgumentNullException.ThrowIfNull(installments);
        var ordered = installments.OrderBy(i => i.Sequence).Select(mapper.Map<PaymentTermInstallmentDto>).ToList();
        return mapper.Map<PaymentTermDto>(term) with { Installments = ordered };
    }
}
