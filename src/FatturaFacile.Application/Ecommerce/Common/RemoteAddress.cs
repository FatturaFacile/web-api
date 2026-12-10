// <copyright file="RemoteAddress.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ecommerce.Common;

/// <summary>
/// The billing address of a shop order.
/// </summary>
/// <param name="Street">The street and number.</param>
/// <param name="PostalCode">The postal code.</param>
/// <param name="City">The city.</param>
/// <param name="State">The state, province or canton.</param>
/// <param name="Country">The two-letter country, upper case, or empty.</param>
public sealed record RemoteAddress(string Street, string PostalCode, string City, string State, string Country);
