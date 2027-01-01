// <copyright file="RtiBillingRunInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ReturnableItems;

/// <summary>The period and counterparty of a billing run.</summary>
public sealed record RtiBillingRunInput(DateOnly? PeriodStart = null, DateOnly? PeriodEnd = null, string? CounterpartyType = null, Guid? CounterpartyId = null);
