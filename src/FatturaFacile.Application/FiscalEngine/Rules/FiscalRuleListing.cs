// <copyright file="FiscalRuleListing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.FiscalEngine;

namespace FatturaFacile.Application.FiscalEngine.Rules;

/// <summary>
/// The sortable and filterable columns of the rule list.
/// </summary>
public static class FiscalRuleListing
{
    /// <summary>Gets the columns.</summary>
    public static GridColumnMap<FiscalRule> Columns { get; } = new GridColumnMap<FiscalRule>()
        .Add("id", r => r.Id)
        .Add("tenant_id", r => r.TenantId)
        .Add("country", r => r.Country)
        .Add("rule_type", r => r.RuleType)
        .Add("code", r => r.Code)
        .Add("value_decimal", r => r.ValueDecimal)
        .Add("valid_from", r => r.ValidFrom)
        .Add("valid_to", r => r.ValidTo)
        .Add("is_active", r => r.IsActive)
        .Add("legal_reference", r => r.LegalReference)
        .Add("created_at", r => r.CreatedAt)
        .Add("updated_at", r => r.UpdatedAt);
}
