// <copyright file="RegistrationReceiptDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>The outcome of a registration.</summary>
/// <param name="Status">The status of the onboarding.</param>
/// <param name="Country">The country.</param>
public sealed record RegistrationReceiptDto(string Status, string Country);
