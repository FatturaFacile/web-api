// <copyright file="ChainGridColumns.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.DownPayments;

namespace FatturaFacile.Application.DownPayments.Chains;

/// <summary>
/// The columns of the list of down-payment chains a client may filter, sort and group by.
/// </summary>
public static class ChainGridColumns
{
    /// <summary>Gets the columns.</summary>
    public static GridColumnMap<DownPaymentChain> Map { get; } = new GridColumnMap<DownPaymentChain>()
        .Add("id", c => c.Id)
        .Add("chain_number", c => c.ChainNumber)
        .Add("source_type", c => c.SourceType)
        .Add("source_number", c => c.SourceNumber)
        .Add("customer_name", c => c.CustomerName)
        .Add("currency", c => c.Currency)
        .Add("jurisdiction", c => c.Jurisdiction)
        .Add("status", c => c.Status)
        .Add("total_contract_gross", c => c.TotalContractGross)
        .Add("total_advance_invoiced_gross", c => c.TotalAdvanceInvoicedGross)
        .Add("residual_order_gross", c => c.ResidualOrderGross)
        .Add("created_at", c => c.CreatedAt);
}
