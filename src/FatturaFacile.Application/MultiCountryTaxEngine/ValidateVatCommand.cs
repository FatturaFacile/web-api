// <copyright file="ValidateVatCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.MultiCountryTaxEngine;

/// <summary>Checks a VAT or UID number.</summary>
/// <param name="CountryCode">The country.</param>
/// <param name="VatNumber">The number.</param>
public sealed record ValidateVatCommand(string? CountryCode, string? VatNumber) : IRequest<VatValidationDto>;
