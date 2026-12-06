// <copyright file="PostAccountingTemplateCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Journals;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.AccountingTemplates;

/// <summary>
/// Posts a template to the journal with the inputs of the user (Laravel "AccountingTemplateController@post").
/// </summary>
/// <param name="Id">The template identifier.</param>
/// <param name="Locale">The locale of the request, for the default journal description.</param>
public sealed record PostAccountingTemplateCommand(Guid Id, string Locale) : ICommand<JournalDto>, ITransactionalRequest, IAccountingTemplateInput
{
    /// <inheritdoc/>
    public decimal? Amount { get; init; }

    /// <inheritdoc/>
    public decimal? TaxRate { get; init; }

    /// <inheritdoc/>
    public IReadOnlyDictionary<string, string?>? Accounts { get; init; }

    /// <inheritdoc/>
    public Guid? CostCenterId { get; init; }

    /// <summary>
    /// Gets the posting date.
    /// </summary>
    public DateOnly? PostingDate { get; init; }

    /// <summary>
    /// Gets the fiscal period; the period of the posting date is used when absent.
    /// </summary>
    public Guid? FiscalPeriodId { get; init; }

    /// <summary>
    /// Gets the journal description; the name of the template is used when absent.
    /// </summary>
    public string? Description { get; init; }

    /// <summary>
    /// Gets the journal status (draft or posted); posted when absent.
    /// </summary>
    public string? Status { get; init; }

    /// <summary>
    /// Gets the ledger books the journal is also posted to.
    /// </summary>
    public IReadOnlyList<string>? PostToLedgers { get; init; }
}
