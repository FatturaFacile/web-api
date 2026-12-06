// <copyright file="SrmDashboardDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Application.Procurement.Performance;

namespace FatturaFacile.Application.Procurement.Srm;

/// <summary>
/// The SRM dashboard: the purchasing pipeline, the spend and the supplier ratings (Laravel "SrmDashboardService::overview").
/// </summary>
/// <param name="Period">The period of the spend and of the ratings.</param>
/// <param name="Requisitions">The requisition figures.</param>
/// <param name="Rfqs">The request for quotation figures.</param>
/// <param name="Orders">The order figures.</param>
/// <param name="Receipts">The goods receipt figures.</param>
/// <param name="BlockedInvoices">The blocked invoice figures.</param>
/// <param name="Spend">The spend figures.</param>
/// <param name="Suppliers">The supplier figures.</param>
/// <param name="Scorecards">The best and the worst rated suppliers.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "A flat response contract that mirrors the Laravel response field by field.")]
public sealed record SrmDashboardDto(
    SrmPeriodDto Period,
    SrmRequisitionsDto Requisitions,
    SrmRfqsDto Rfqs,
    SrmOrdersDto Orders,
    SrmReceiptsDto Receipts,
    SrmBlockedInvoicesDto BlockedInvoices,
    SrmSpendDto Spend,
    SrmSuppliersDto Suppliers,
    SrmScorecardsDto Scorecards);
