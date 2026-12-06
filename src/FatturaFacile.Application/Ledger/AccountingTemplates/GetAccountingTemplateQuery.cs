// <copyright file="GetAccountingTemplateQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.AccountingTemplates;

/// <summary>
/// Gets one accounting template, active or not.
/// </summary>
/// <param name="Id">The template identifier.</param>
/// <param name="Locale">The locale of the request.</param>
public sealed record GetAccountingTemplateQuery(Guid Id, string Locale) : IQuery<AccountingTemplateDto>;
