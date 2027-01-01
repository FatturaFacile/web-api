// <copyright file="RtiBillingPreviewDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ReturnableItems;

/// <summary>What a run would bill to one counterparty in one currency.</summary>
public sealed record RtiBillingPreviewDto(string CounterpartyType, Guid CounterpartyId, string Currency, decimal Total, IReadOnlyList<RtiBillingLineDto> Lines);
