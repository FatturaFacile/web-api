// <copyright file="PaymentBatchFileDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Treasury.PaymentBatches;

/// <summary>
/// The pain.001 file of a payment batch.
/// </summary>
/// <param name="FileName">The name of the file, the reference of the batch with ".xml".</param>
/// <param name="Content">The XML text.</param>
public sealed record PaymentBatchFileDto(string FileName, string Content);
