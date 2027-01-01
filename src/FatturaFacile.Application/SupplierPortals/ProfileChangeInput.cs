// <copyright file="ProfileChangeInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>The body of a change request.</summary>
/// <param name="CompanyName">The company name.</param>
/// <param name="Email">The email.</param>
/// <param name="Phone">The phone.</param>
/// <param name="Pec">The certified email.</param>
/// <param name="SdiCode">The SDI code.</param>
/// <param name="Reason">The reason.</param>
public sealed record ProfileChangeInput(string? CompanyName, string? Email, string? Phone, string? Pec, string? SdiCode, string? Reason);
