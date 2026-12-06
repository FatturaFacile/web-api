// <copyright file="AccountingTemplateParameterInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ledger.AccountingTemplates;

/// <summary>
/// A parameter of a template as the request sent it, before validation.
/// </summary>
/// <param name="Key">The parameter key.</param>
/// <param name="Type">The parameter type.</param>
public sealed record AccountingTemplateParameterInput(string? Key, string? Type);
