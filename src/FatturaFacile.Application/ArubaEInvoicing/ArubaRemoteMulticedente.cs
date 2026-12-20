// <copyright file="ArubaRemoteMulticedente.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ArubaEInvoicing;

/// <summary>A company managed through an Aruba account, as Aruba lists it.</summary>
/// <param name="Id">The identifier at Aruba.</param>
/// <param name="CountryCode">The country of the company.</param>
/// <param name="VatCode">The VAT number of the company.</param>
/// <param name="Description">The name of the company.</param>
/// <param name="Status">The state at Aruba.</param>
/// <param name="UsedSpaceKb">The space used, in kilobytes.</param>
/// <param name="CreatedAt">When Aruba created the company.</param>
public sealed record ArubaRemoteMulticedente(string Id, string? CountryCode, string? VatCode, string? Description, string? Status, int? UsedSpaceKb, DateTime? CreatedAt);
