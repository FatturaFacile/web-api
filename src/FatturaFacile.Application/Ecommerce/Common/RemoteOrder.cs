// <copyright file="RemoteOrder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ecommerce.Common;

/// <summary>
/// An order of a shop in the form every driver returns.
/// </summary>
/// <param name="RemoteId">The order in the shop.</param>
/// <param name="Number">The number the customer sees.</param>
/// <param name="Status">The status as the platform names it.</param>
/// <param name="CanonicalStatus">The platform independent status, see <see cref="Domain.Ecommerce.CanonicalOrderStatuses"/>.</param>
/// <param name="Currency">The three-letter currency.</param>
/// <param name="Date">The date of the order.</param>
/// <param name="Customer">The customer.</param>
/// <param name="Lines">The lines, shipping included.</param>
public sealed record RemoteOrder(
    string RemoteId,
    string Number,
    string Status,
    string CanonicalStatus,
    string Currency,
    DateOnly Date,
    RemoteCustomer Customer,
    IReadOnlyList<RemoteOrderLine> Lines);
