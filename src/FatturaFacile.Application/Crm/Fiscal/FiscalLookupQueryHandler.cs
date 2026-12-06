// <copyright file="FiscalLookupQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Crm.Fiscal;

/// <summary>
/// Handles <see cref="FiscalLookupQuery"/>: the VAT number is looked up first, else the UID number.
/// </summary>
/// <param name="lookup">The fiscal registry lookup.</param>
public sealed class FiscalLookupQueryHandler(IFiscalRegistryLookup lookup) : IRequestHandler<FiscalLookupQuery, FiscalLookupResult>
{
    /// <summary>
    /// The identifier type of a VAT number.
    /// </summary>
    public const string VatType = "vat";

    /// <summary>
    /// The identifier type of a UID number.
    /// </summary>
    public const string UidType = "uid";

    /// <inheritdoc/>
    public Task<FiscalLookupResult> Handle(FiscalLookupQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        var country = request.Country!.Trim().ToUpperInvariant();
        return string.IsNullOrWhiteSpace(request.VatNumber)
            ? lookup.LookupAsync(country, UidType, request.UidNumber!, cancellationToken)
            : lookup.LookupAsync(country, VatType, request.VatNumber, cancellationToken);
    }
}
