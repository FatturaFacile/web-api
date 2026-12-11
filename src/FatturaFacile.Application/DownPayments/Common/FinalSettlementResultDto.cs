// <copyright file="FinalSettlementResultDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DownPayments.Common;

/// <summary>
/// The final settlement invoice that was issued, with the chain as it is now.
/// </summary>
/// <param name="InvoiceId">The invoice.</param>
/// <param name="InvoiceNumber">Its number.</param>
/// <param name="Chain">The chain.</param>
public sealed record FinalSettlementResultDto(Guid InvoiceId, string InvoiceNumber, ChainDetailDto Chain);
