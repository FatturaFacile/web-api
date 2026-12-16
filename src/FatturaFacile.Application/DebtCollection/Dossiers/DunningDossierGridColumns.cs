// <copyright file="DunningDossierGridColumns.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.DebtCollection;

namespace FatturaFacile.Application.DebtCollection.Dossiers;

/// <summary>The columns of the list of enforcement dossiers.</summary>
public static class DunningDossierGridColumns
{
    /// <summary>Gets the columns.</summary>
    public static GridColumnMap<DunningDossier> Map { get; } = new GridColumnMap<DunningDossier>()
        .Add("id", d => d.Id)
        .Add("number", d => d.Number)
        .Add("customer_id", d => d.CustomerId)
        .Add("currency", d => d.Currency)
        .Add("principal", d => d.Principal)
        .Add("interest", d => d.Interest)
        .Add("fee", d => d.Fee)
        .Add("total", d => d.Total)
        .Add("status", d => d.Status)
        .Add("locale", d => d.Locale)
        .Add("generated_at", d => d.GeneratedAt)
        .Add("submitted_at", d => d.SubmittedAt)
        .Add("created_at", d => d.CreatedAt);
}
