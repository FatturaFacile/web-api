// <copyright file="SaveAccountingTemplateCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.AccountingTemplates;

/// <summary>
/// Creates a template of the tenant (no <see cref="Id"/>) or changes one: on a change only the fields that are present are
/// replaced (Laravel "StoreAccountingTemplateRequest" with "sometimes").
/// </summary>
/// <param name="Locale">The locale of the request.</param>
/// <param name="Id">The template to change, or <see langword="null"/> to create one.</param>
public sealed record SaveAccountingTemplateCommand(string Locale, Guid? Id = null) : ICommand<AccountingTemplateDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the code.
    /// </summary>
    public Optional<string?> Code { get; init; }

    /// <summary>
    /// Gets the category.
    /// </summary>
    public Optional<string?> Category { get; init; }

    /// <summary>
    /// Gets the journal type.
    /// </summary>
    public Optional<string?> JournalType { get; init; }

    /// <summary>
    /// Gets the ledger type.
    /// </summary>
    public Optional<string?> LedgerType { get; init; }

    /// <summary>
    /// Gets the names by locale.
    /// </summary>
    public Optional<IReadOnlyDictionary<string, string?>?> Names { get; init; }

    /// <summary>
    /// Gets the descriptions by locale.
    /// </summary>
    public Optional<IReadOnlyDictionary<string, string?>?> Descriptions { get; init; }

    /// <summary>
    /// Gets the parameters.
    /// </summary>
    public Optional<IReadOnlyList<AccountingTemplateParameterInput>?> Parameters { get; init; }

    /// <summary>
    /// Gets the lines.
    /// </summary>
    public Optional<IReadOnlyList<AccountingTemplateLineInput>?> Lines { get; init; }

    /// <summary>
    /// Gets the active flag.
    /// </summary>
    public Optional<bool?> IsActive { get; init; }
}
