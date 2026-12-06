// <copyright file="PreviewAccountingTemplateQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.AccountingTemplates;

/// <summary>
/// Previews the lines a template yields for the inputs of the user; nothing is written.
/// </summary>
/// <param name="Id">The template identifier.</param>
public sealed record PreviewAccountingTemplateQuery(Guid Id) : IQuery<AccountingTemplatePreviewDto>, IAccountingTemplateInput
{
    /// <inheritdoc/>
    public decimal? Amount { get; init; }

    /// <inheritdoc/>
    public decimal? TaxRate { get; init; }

    /// <inheritdoc/>
    public IReadOnlyDictionary<string, string?>? Accounts { get; init; }

    /// <inheritdoc/>
    public Guid? CostCenterId { get; init; }
}
