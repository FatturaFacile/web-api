// <copyright file="ResolveTaxCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.MultiCountryTaxEngine;

/// <summary>Handles <see cref="ResolveTaxCommand"/>.</summary>
/// <param name="resolver">The resolution.</param>
public sealed class ResolveTaxCommandHandler(TaxRegimeResolver resolver) : IRequestHandler<ResolveTaxCommand, TaxResolutionDto>
{
    /// <inheritdoc/>
    public Task<TaxResolutionDto> Handle(ResolveTaxCommand request, CancellationToken cancellationToken) =>
        resolver.ResolveAsync(request, cancellationToken);
}
