// <copyright file="RtiBillingGroup.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ReturnableItems;

namespace FatturaFacile.Application.ReturnableItems;

/// <summary>The lines of one counterparty and currency of a run.</summary>
/// <param name="CounterpartyType">The counterparty type.</param>
/// <param name="CounterpartyId">The counterparty identifier.</param>
/// <param name="Currency">The currency.</param>
/// <param name="Lines">The lines.</param>
public sealed record RtiBillingGroup(string CounterpartyType, Guid CounterpartyId, string Currency, IReadOnlyList<RtiDemurrageBillingLine> Lines);
