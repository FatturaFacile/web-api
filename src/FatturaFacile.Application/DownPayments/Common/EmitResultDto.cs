// <copyright file="EmitResultDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DownPayments.Common;

/// <summary>
/// What the emission of an installment produced, with the chain as it is now.
/// </summary>
/// <param name="Instrument">The instrument of the installment.</param>
/// <param name="LinkId">The link of the advance invoice or pro-forma request.</param>
/// <param name="DocumentId">The invoice, pro-forma or deposit receipt.</param>
/// <param name="DepositId">The deposit, for a receipt.</param>
/// <param name="Chain">The chain.</param>
public sealed record EmitResultDto(string Instrument, Guid? LinkId, Guid? DocumentId, Guid? DepositId, ChainDetailDto Chain);
