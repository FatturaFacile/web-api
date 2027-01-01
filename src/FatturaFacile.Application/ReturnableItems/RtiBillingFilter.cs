// <copyright file="RtiBillingFilter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ReturnableItems;

/// <summary>The filters of the billing list.</summary>
public sealed record RtiBillingFilter(string? Status = null, string? BillingType = null, string? CounterpartyType = null, Guid? CounterpartyId = null);
