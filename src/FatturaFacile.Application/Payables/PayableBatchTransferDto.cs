// <copyright file="PayableBatchTransferDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Responses;

namespace FatturaFacile.Application.Payables;

/// <summary>
/// A bank transfer of a batch: one per supplier and creditor IBAN.
/// </summary>
/// <param name="Iban">The creditor IBAN.</param>
/// <param name="SupplierId">The supplier.</param>
/// <param name="SupplierName">The name of the supplier.</param>
/// <param name="Currency">The currency.</param>
/// <param name="GrossAmount">The sum of the open amounts.</param>
/// <param name="SetOffAmount">The credit notes offset.</param>
/// <param name="SkontoSavings">The cash discount.</param>
/// <param name="NetAmount">The cash to transfer.</param>
/// <param name="Lines">The invoices the transfer pays.</param>
public sealed record PayableBatchTransferDto(
    string Iban,
    Guid SupplierId,
    string? SupplierName,
    string Currency,
    [property: FixedScaleDecimal(2)] decimal GrossAmount,
    [property: FixedScaleDecimal(2)] decimal SetOffAmount,
    [property: FixedScaleDecimal(2)] decimal SkontoSavings,
    [property: FixedScaleDecimal(2)] decimal NetAmount,
    IReadOnlyList<PayableBatchLineDto> Lines);
