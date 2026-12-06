// <copyright file="PreviewAccountingTemplateQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ledger.AccountingTemplates;

/// <summary>
/// Validates <see cref="PreviewAccountingTemplateQuery"/> with the rules of Laravel "PreviewAccountingTemplateRequest".
/// </summary>
/// <param name="references">The lookup of the cost centers.</param>
public sealed class PreviewAccountingTemplateQueryValidator(ILedgerReferenceLookup references)
    : AccountingTemplateInputValidator<PreviewAccountingTemplateQuery>(references);
