// <copyright file="ListChartTemplatesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.ValueObjects;

namespace FatturaFacile.Application.Ledger.Templates;

/// <summary>
/// Lists the standard charts of accounts that can be imported ("GET /api/v1/general-ledger/account-templates").
/// </summary>
/// <param name="Locale">The locale of the texts and of the UI copy.</param>
public sealed record ListChartTemplatesQuery(LocaleCode Locale) : IQuery<ChartTemplateListDto>;
