// <copyright file="CreditNoteResultDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DownPayments.Common;

/// <summary>
/// The credit note that was issued against an advance invoice, with the chain as it is now.
/// </summary>
/// <param name="CreditNoteId">The credit note.</param>
/// <param name="CreditNoteNumber">Its number.</param>
/// <param name="Chain">The chain.</param>
public sealed record CreditNoteResultDto(Guid? CreditNoteId, string? CreditNoteNumber, ChainDetailDto Chain);
