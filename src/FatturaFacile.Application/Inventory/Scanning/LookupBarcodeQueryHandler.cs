// <copyright file="LookupBarcodeQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Inventory.Scanning;

/// <summary>
/// Handles <see cref="LookupBarcodeQuery"/>.
/// </summary>
/// <param name="lookup">The lookup service.</param>
public sealed class LookupBarcodeQueryHandler(BarcodeLookupService lookup) : IRequestHandler<LookupBarcodeQuery, BarcodeLookupResult>
{
    /// <inheritdoc/>
    public Task<BarcodeLookupResult> Handle(LookupBarcodeQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return lookup.LookupAsync(request.Code!, request.WarehouseId, cancellationToken);
    }
}
