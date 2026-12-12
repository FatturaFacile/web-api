// <copyright file="PaymentBatchExportDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Treasury.PaymentBatches;

/// <summary>
/// The answer of the export of a payment batch: the pain.001 file was generated and frozen, and it must still be sent to the bank.
/// </summary>
/// <param name="ExecutionId">The record of the export.</param>
/// <param name="Status">The status of the batch, "exported".</param>
public sealed record PaymentBatchExportDto(Guid ExecutionId, string Status);
