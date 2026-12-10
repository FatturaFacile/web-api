// <copyright file="ScanBarcodeQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Inventory.Scanning;

/// <summary>
/// Handles <see cref="ScanBarcodeQuery"/>.
/// </summary>
/// <param name="scanner">The scanner.</param>
public sealed class ScanBarcodeQueryHandler(BarcodeScanner scanner) : IRequestHandler<ScanBarcodeQuery, IReadOnlyDictionary<string, object?>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyDictionary<string, object?>> Handle(ScanBarcodeQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return scanner.ScanAsync(request.RawPayload.Value!, cancellationToken);
    }
}
