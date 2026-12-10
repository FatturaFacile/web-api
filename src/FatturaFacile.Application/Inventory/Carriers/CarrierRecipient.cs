// <copyright file="CarrierRecipient.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Inventory.Carriers;

/// <summary>
/// The address of the recipient of a parcel.
/// </summary>
/// <param name="Name">The name (at most 150 characters).</param>
/// <param name="Address">The street address (at most 255 characters).</param>
/// <param name="City">The city (at most 100 characters).</param>
/// <param name="PostalCode">The postal code (at most 20 characters).</param>
/// <param name="Country">The ISO 3166 alpha-2 country code.</param>
/// <param name="Phone">The phone (at most 50 characters).</param>
/// <param name="Email">The e-mail address.</param>
public sealed record CarrierRecipient(string? Name, string? Address, string? City, string? PostalCode, string? Country, string? Phone, string? Email);
