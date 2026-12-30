// <copyright file="ValidateVatCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.MultiCountryTaxEngine;

/// <summary>Handles <see cref="ValidateVatCommand"/>.</summary>
/// <param name="numbers">The number check.</param>
public sealed class ValidateVatCommandHandler(VatNumberCheck numbers) : IRequestHandler<ValidateVatCommand, VatValidationDto>
{
    /// <inheritdoc/>
    public Task<VatValidationDto> Handle(ValidateVatCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return numbers.CheckAsync(request.CountryCode!, request.VatNumber!, cancellationToken);
    }
}
