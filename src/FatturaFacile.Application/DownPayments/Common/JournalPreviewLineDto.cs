// <copyright file="JournalPreviewLineDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Responses;

namespace FatturaFacile.Application.DownPayments.Common;

/// <summary>
/// A line of the ledger entry a step would post, by account role.
/// </summary>
/// <param name="Account">The account role (receivables, customer_advances, output_vat, deposits_received, ...).</param>
/// <param name="Debit">The debit.</param>
/// <param name="Credit">The credit.</param>
public sealed record JournalPreviewLineDto(
    string Account,
    [property: FixedScaleDecimal(2)] decimal Debit,
    [property: FixedScaleDecimal(2)] decimal Credit);
