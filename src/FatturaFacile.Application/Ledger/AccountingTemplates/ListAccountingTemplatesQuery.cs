// <copyright file="ListAccountingTemplatesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.AccountingTemplates;

/// <summary>
/// Lists the active accounting templates the tenant sees: the system templates and its own.
/// </summary>
/// <param name="Locale">The locale of the request.</param>
/// <param name="Category">The category filter, when any.</param>
public sealed record ListAccountingTemplatesQuery(string Locale, string? Category = null) : IQuery<IReadOnlyList<AccountingTemplateDto>>;
