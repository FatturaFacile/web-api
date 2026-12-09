// <copyright file="SyncCommissionsResultDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AgentCommissions.Ledger;

/// <summary>
/// How many invoices a synchronisation looked at.
/// </summary>
/// <param name="PeriodInvoices">The invoices issued in the requested period (0 without a period).</param>
/// <param name="OpenInvoices">The invoices whose commission was not fully released.</param>
public sealed record SyncCommissionsResultDto(int PeriodInvoices, int OpenInvoices);
