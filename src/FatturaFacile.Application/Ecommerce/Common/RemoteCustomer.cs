// <copyright file="RemoteCustomer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ecommerce.Common;

/// <summary>
/// The customer of a shop order.
/// </summary>
/// <param name="RemoteId">The customer in the shop, when the order was not placed as a guest.</param>
/// <param name="Email">The e-mail address, lower case, or empty.</param>
/// <param name="FirstName">The first name.</param>
/// <param name="LastName">The last name.</param>
/// <param name="Company">The company name.</param>
/// <param name="Phone">The phone number.</param>
/// <param name="Address">The billing address.</param>
public sealed record RemoteCustomer(
    string? RemoteId,
    string Email,
    string FirstName,
    string LastName,
    string Company,
    string Phone,
    RemoteAddress Address);
