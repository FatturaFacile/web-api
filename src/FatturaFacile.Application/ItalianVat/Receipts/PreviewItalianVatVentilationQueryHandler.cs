// <copyright file="PreviewItalianVatVentilationQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.ItalianVat.Receipts;

/// <summary>
/// Handles <see cref="PreviewItalianVatVentilationQuery"/>.
/// </summary>
public sealed class PreviewItalianVatVentilationQueryHandler : IRequestHandler<PreviewItalianVatVentilationQuery, ItalianVatVentilationResult>
{
    /// <inheritdoc/>
    public Task<ItalianVatVentilationResult> Handle(PreviewItalianVatVentilationQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return Task.FromResult(ItalianVatVentilationCalculator.Ventilate(request.GrossTakings!.Value, request.PurchaseBasis!));
    }
}
