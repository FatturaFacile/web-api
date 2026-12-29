// <copyright file="BillingOverviewRowDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Tools.Billing;

/// <summary>A saved invoice or quote in the list.</summary>
/// <param name="Id">The identifier of the draft.</param>
/// <param name="Number">The number of the document.</param>
/// <param name="Customer">The name of the customer.</param>
/// <param name="Date">The date as stored, "yyyy-MM-dd".</param>
/// <param name="Currency">The currency.</param>
/// <param name="Total">The total.</param>
/// <param name="Status">The status, see <see cref="BillingStatuses"/>.</param>
public sealed record BillingOverviewRowDto(Guid Id, string Number, string Customer, string Date, string Currency, decimal Total, string Status);
