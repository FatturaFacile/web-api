// <copyright file="AccountingTemplatePresenter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.Application.Ledger.AccountingTemplates;

/// <summary>
/// Builds the API representation of accounting templates.
/// </summary>
public static class AccountingTemplatePresenter
{
    /// <summary>
    /// Builds the representation of a template.
    /// </summary>
    /// <param name="template">The template.</param>
    /// <param name="locale">The locale of the request.</param>
    /// <returns>The representation.</returns>
    public static AccountingTemplateDto ToDto(AccountingTemplate template, string locale)
    {
        ArgumentNullException.ThrowIfNull(template);
        return new AccountingTemplateDto(
            template.Id,
            template.Code,
            template.Category,
            template.JournalType,
            template.LedgerType,
            template.LocalizedName(locale),
            template.NamesJson,
            template.LocalizedDescription(locale),
            template.DescriptionsJson,
            template.ParametersJson,
            template.LinesJson,
            template.IsSystem,
            template.IsActive);
    }
}
