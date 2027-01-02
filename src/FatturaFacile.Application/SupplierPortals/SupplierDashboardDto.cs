// <copyright file="SupplierDashboardDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>What waits for the supplier.</summary>
/// <param name="OpenRfqs">Requests for quotation that can still be answered.</param>
/// <param name="OrdersToConfirm">Sent orders without a confirmation or open proposal.</param>
/// <param name="ChangeProposalsPending">Proposals waiting for the buyer.</param>
/// <param name="AsnsInTransit">Shipping notices on their way.</param>
/// <param name="Compliance">The documents.</param>
/// <param name="Invoices">The invoices.</param>
public sealed record SupplierDashboardDto(int OpenRfqs, int OrdersToConfirm, int ChangeProposalsPending, int AsnsInTransit, SupplierComplianceCountersDto Compliance, SupplierInvoiceCountersDto Invoices);
