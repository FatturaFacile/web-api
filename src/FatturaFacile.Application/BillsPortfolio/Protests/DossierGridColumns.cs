// <copyright file="DossierGridColumns.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.BillsPortfolio;

namespace FatturaFacile.Application.BillsPortfolio.Protests;

/// <summary>The grid columns of the protest cases.</summary>
public static class DossierGridColumns
{
    /// <summary>Gets the columns.</summary>
    public static GridColumnMap<ProtestDossier> Map { get; } = new GridColumnMap<ProtestDossier>()
        .Add("id", d => d.Id)
        .Add("case_number", d => d.CaseNumber)
        .Add("kind", d => d.Kind)
        .Add("recovery_status", d => d.RecoveryStatus)
        .Add("customer_id", d => d.CustomerId)
        .Add("portfolio_effect_id", d => d.PortfolioEffectId)
        .Add("event_date", d => d.EventDate)
        .Add("nominal_amount", d => d.NominalAmount)
        .Add("total_recharged_amount", d => d.TotalRechargedAmount)
        .Add("created_at", d => d.CreatedAt);
}
