// <copyright file="CompletePosOrderCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.PointOfSale;

/// <summary>Handles <see cref="CompletePosOrderCommand"/>.</summary>
/// <param name="checkout">The checkout.</param>
public sealed class CompletePosOrderCommandHandler(PosCheckout checkout) : IRequestHandler<CompletePosOrderCommand, PosOrderResult>
{
    /// <inheritdoc/>
    public Task<PosOrderResult> Handle(CompletePosOrderCommand request, CancellationToken cancellationToken) =>
        checkout.CompleteAsync(request, fromSync: false, cancellationToken);
}
