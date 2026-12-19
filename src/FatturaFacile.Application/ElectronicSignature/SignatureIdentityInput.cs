// <copyright file="SignatureIdentityInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ElectronicSignature;

/// <summary>The identity data the sender knows about a recipient.</summary>
/// <param name="FiscalCode">The fiscal code.</param>
/// <param name="AhvNumber">The Swiss AHV number.</param>
/// <param name="Country">The country, two letters.</param>
public sealed record SignatureIdentityInput(string? FiscalCode, string? AhvNumber, string? Country);
