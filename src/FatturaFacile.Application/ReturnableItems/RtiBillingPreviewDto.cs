// <copyright file="RtiBillingPreviewDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ReturnableItems;

/// <summary>What a run would bill to one counterparty in one currency.</summary>
/// <param name="CounterpartyType">The counterparty type.</param>
/// <param name="CounterpartyId">The counterparty identifier.</param>
/// <param name="Currency">The currency.</param>
/// <param name="Total">The total.</param>
/// <param name="Lines">The lines.</param>
public sealed record RtiBillingPreviewDto(string CounterpartyType, Guid CounterpartyId, string Currency, decimal Total, IReadOnlyList<RtiBillingLineDto> Lines);
