// <copyright file="AccountingTemplateLineInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ledger.AccountingTemplates;

/// <summary>
/// A line of a template as the request sent it, before validation.
/// </summary>
/// <param name="Account">The account placeholder, code or identifier.</param>
/// <param name="Side">The side (debit or credit).</param>
/// <param name="Amount">The amount the line carries (amount, tax or gross).</param>
/// <param name="Description">The line description.</param>
public sealed record AccountingTemplateLineInput(string? Account, string? Side, string? Amount, string? Description);
