// <copyright file="RegistryCompany.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierMaster;

/// <summary>A company of the Swiss commercial register.</summary>
/// <param name="Name">The name.</param>
/// <param name="Uid">The UID.</param>
/// <param name="LegalSeat">The seat.</param>
/// <param name="LegalForm">The legal form.</param>
/// <param name="Active">Whether it is active.</param>
public sealed record RegistryCompany(string? Name, string? Uid, string? LegalSeat, string? LegalForm, bool Active);
