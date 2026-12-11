// <copyright file="VatMatrixRowDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Responses;

namespace FatturaFacile.Application.DownPayments.Common;

/// <summary>
/// One row of the analytical matrix of a chain: a VAT rate with what the source holds, what the advance invoices and pro-forma requests
/// took of it, what credit notes gave back, what the final invoice deducted and what is still open.
/// </summary>
/// <param name="VatRate">The VAT rate in percent.</param>
/// <param name="ContractNet">The net of the source.</param>
/// <param name="ContractVat">The VAT of the source.</param>
/// <param name="ContractGross">The gross of the source.</param>
/// <param name="RequestedNet">The net of the open pro-forma requests.</param>
/// <param name="RequestedVat">The VAT of the open pro-forma requests.</param>
/// <param name="RequestedGross">The gross of the open pro-forma requests.</param>
/// <param name="InvoicedNet">The net of the advance invoices.</param>
/// <param name="InvoicedVat">The VAT of the advance invoices.</param>
/// <param name="InvoicedGross">The gross of the advance invoices.</param>
/// <param name="CreditedNet">The net credited.</param>
/// <param name="CreditedVat">The VAT credited.</param>
/// <param name="CreditedGross">The gross credited.</param>
/// <param name="SettledNet">The net deducted by the final invoice.</param>
/// <param name="SettledVat">The VAT deducted by the final invoice.</param>
/// <param name="SettledGross">The gross deducted by the final invoice.</param>
/// <param name="DeductibleNet">The net of the advances still deductible.</param>
/// <param name="DeductibleVat">The VAT of the advances still deductible.</param>
/// <param name="DeductibleGross">The gross of the advances still deductible.</param>
/// <param name="ResidualNet">The net of the order still open.</param>
/// <param name="ResidualVat">The VAT of the order still open.</param>
/// <param name="ResidualGross">The gross of the order still open.</param>
public sealed record VatMatrixRowDto(
    [property: FixedScaleDecimal(2)] decimal VatRate,
    [property: FixedScaleDecimal(2)] decimal ContractNet,
    [property: FixedScaleDecimal(2)] decimal ContractVat,
    [property: FixedScaleDecimal(2)] decimal ContractGross,
    [property: FixedScaleDecimal(2)] decimal RequestedNet,
    [property: FixedScaleDecimal(2)] decimal RequestedVat,
    [property: FixedScaleDecimal(2)] decimal RequestedGross,
    [property: FixedScaleDecimal(2)] decimal InvoicedNet,
    [property: FixedScaleDecimal(2)] decimal InvoicedVat,
    [property: FixedScaleDecimal(2)] decimal InvoicedGross,
    [property: FixedScaleDecimal(2)] decimal CreditedNet,
    [property: FixedScaleDecimal(2)] decimal CreditedVat,
    [property: FixedScaleDecimal(2)] decimal CreditedGross,
    [property: FixedScaleDecimal(2)] decimal SettledNet,
    [property: FixedScaleDecimal(2)] decimal SettledVat,
    [property: FixedScaleDecimal(2)] decimal SettledGross,
    [property: FixedScaleDecimal(2)] decimal DeductibleNet,
    [property: FixedScaleDecimal(2)] decimal DeductibleVat,
    [property: FixedScaleDecimal(2)] decimal DeductibleGross,
    [property: FixedScaleDecimal(2)] decimal ResidualNet,
    [property: FixedScaleDecimal(2)] decimal ResidualVat,
    [property: FixedScaleDecimal(2)] decimal ResidualGross);
