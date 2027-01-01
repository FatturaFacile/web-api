// <copyright file="LookupViesCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.SupplierMaster;

/// <summary>Checks a VAT number with VIES, and records the verification on a supplier.</summary>
/// <param name="CountryCode">The country.</param>
/// <param name="VatNumber">The number.</param>
/// <param name="SupplierId">The supplier.</param>
public sealed record LookupViesCommand(string? CountryCode, string? VatNumber, Guid? SupplierId) : IRequest<ViesLookupResult>;
