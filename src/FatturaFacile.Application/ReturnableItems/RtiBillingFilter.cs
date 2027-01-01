// <copyright file="RtiBillingFilter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ReturnableItems;

/// <summary>The filters of the billing list.</summary>
/// <param name="Status">The status.</param>
/// <param name="BillingType">The billing type.</param>
/// <param name="CounterpartyType">The counterparty type.</param>
/// <param name="CounterpartyId">The counterparty identifier.</param>
public sealed record RtiBillingFilter(string? Status = null, string? BillingType = null, string? CounterpartyType = null, Guid? CounterpartyId = null);
