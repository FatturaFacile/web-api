// <copyright file="PagoPaListings.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.PagoPaEbillHub;

namespace FatturaFacile.Application.PagoPa;

/// <summary>The grid columns of the lists of PagoPA.</summary>
public static class PagoPaListings
{
    /// <summary>Gets the columns of the configurations.</summary>
    public static GridColumnMap<PagoPaIntermediaryConfig> Configs { get; } = new GridColumnMap<PagoPaIntermediaryConfig>()
        .Add("id", x => x.Id)
        .Add("company_id", x => x.CompanyId)
        .Add("creditor_fiscal_code", x => x.CreditorFiscalCode)
        .Add("creditor_name", x => x.CreditorName)
        .Add("station_id", x => x.StationId)
        .Add("intermediary_id", x => x.IntermediaryId)
        .Add("aux_digit", x => x.AuxDigit)
        .Add("provider", x => x.Provider)
        .Add("is_active", x => x.IsActive)
        .Add("created_at", x => x.CreatedAt);

    /// <summary>Gets the columns of the debt positions.</summary>
    public static GridColumnMap<PagoPaDebtPosition> DebtPositions { get; } = new GridColumnMap<PagoPaDebtPosition>()
        .Add("id", x => x.Id)
        .Add("config_id", x => x.ConfigId)
        .Add("customer_id", x => x.CustomerId)
        .Add("invoice_id", x => x.InvoiceId)
        .Add("iuv", x => x.Iuv)
        .Add("notice_number", x => x.NoticeNumber)
        .Add("debtor_fiscal_code", x => x.DebtorFiscalCode)
        .Add("debtor_full_name", x => x.DebtorFullName)
        .Add("amount_cents", x => x.AmountCents)
        .Add("paid_amount_cents", x => x.PaidAmountCents)
        .Add("due_date", x => x.DueDate)
        .Add("gpd_sync_status", x => x.GpdSyncStatus)
        .Add("payment_status", x => x.PaymentStatus)
        .Add("created_at", x => x.CreatedAt);

    /// <summary>Gets the columns of the flows of the settlement.</summary>
    public static GridColumnMap<PagoPaFdrFlow> FdrFlows { get; } = new GridColumnMap<PagoPaFdrFlow>()
        .Add("id", x => x.Id)
        .Add("config_id", x => x.ConfigId)
        .Add("flow_id", x => x.FlowId)
        .Add("flow_date", x => x.FlowDate)
        .Add("psp_id", x => x.PspId)
        .Add("psp_name", x => x.PspName)
        .Add("iur", x => x.Iur)
        .Add("regulation_date", x => x.RegulationDate)
        .Add("total_amount_cents", x => x.TotalAmountCents)
        .Add("reconciliation_status", x => x.ReconciliationStatus)
        .Add("created_at", x => x.CreatedAt);

    /// <summary>Gets the columns of the telematic receipts.</summary>
    public static GridColumnMap<PagoPaRtReceipt> Receipts { get; } = new GridColumnMap<PagoPaRtReceipt>()
        .Add("id", x => x.Id)
        .Add("config_id", x => x.ConfigId)
        .Add("debt_position_id", x => x.DebtPositionId)
        .Add("iuv", x => x.Iuv)
        .Add("notice_number", x => x.NoticeNumber)
        .Add("ccp", x => x.Ccp)
        .Add("psp_id", x => x.PspId)
        .Add("paid_amount_cents", x => x.PaidAmountCents)
        .Add("payment_timestamp", x => x.PaymentTimestamp)
        .Add("reconciliation_status", x => x.ReconciliationStatus)
        .Add("created_at", x => x.CreatedAt);
}
