// <copyright file="SwissdecReceiptDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>The receipt of a salary declaration handed over for transmission.</summary>
/// <param name="DeclarationId">The reference of the receipt.</param>
/// <param name="ReceivedAt">When the declaration was received.</param>
/// <param name="Status">The status of the transmission.</param>
public sealed record SwissdecReceiptDto(string DeclarationId, DateTime ReceivedAt, string Status);
