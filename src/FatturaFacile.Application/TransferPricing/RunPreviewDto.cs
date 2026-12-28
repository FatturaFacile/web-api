// <copyright file="RunPreviewDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.TransferPricing;

/// <summary>A simulation that is not stored.</summary>
/// <param name="Header">The period and totals.</param>
/// <param name="Waterfall">The cost base waterfall.</param>
/// <param name="ByAgreement">The distribution per recipient.</param>
/// <param name="InvoicesPreview">The invoices an approval would issue.</param>
/// <param name="CostSources">The collected costs.</param>
public sealed record RunPreviewDto(
    RunPreviewHeaderDto Header,
    IReadOnlyList<RunWaterfallStepDto> Waterfall,
    IReadOnlyList<RunByAgreementDto> ByAgreement,
    IReadOnlyList<RunInvoicePreviewDto> InvoicesPreview,
    IReadOnlyList<RunCostSourceDto> CostSources);
