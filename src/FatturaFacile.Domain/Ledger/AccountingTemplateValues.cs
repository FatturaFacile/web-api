// <copyright file="AccountingTemplateValues.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Ledger;

/// <summary>
/// The editable attributes of an accounting template, applied as a whole by <see cref="AccountingTemplate.Apply"/>.
/// </summary>
/// <param name="Code">The unique code of the template within the tenant.</param>
/// <param name="Category">The category.</param>
/// <param name="JournalType">The journal type.</param>
/// <param name="LedgerType">The ledger the posting goes to.</param>
/// <param name="Names">The names by locale (it, de, fr and en are required).</param>
/// <param name="Descriptions">The descriptions by locale, when any.</param>
/// <param name="Parameters">The parameters the user fills.</param>
/// <param name="Lines">The lines (at least two).</param>
/// <param name="IsActive">Whether the template is offered.</param>
public sealed record AccountingTemplateValues(
    string Code,
    string Category,
    string JournalType,
    string LedgerType,
    IReadOnlyDictionary<string, string> Names,
    IReadOnlyDictionary<string, string?>? Descriptions,
    IReadOnlyList<AccountingTemplateParameter> Parameters,
    IReadOnlyList<AccountingTemplateLine> Lines,
    bool IsActive);
