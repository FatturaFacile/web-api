// <copyright file="QrBillParty.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SwissFiscal;

/// <summary>
/// The structured postal address of a QR-bill party, as sent.
/// </summary>
/// <param name="Name">The name.</param>
/// <param name="Street">The street.</param>
/// <param name="BuildingNumber">The building number.</param>
/// <param name="PostalCode">The postal code.</param>
/// <param name="Town">The town.</param>
/// <param name="Country">The two-letter country code.</param>
public sealed record QrBillParty(string? Name, string? Street, string? BuildingNumber, string? PostalCode, string? Town, string? Country);
