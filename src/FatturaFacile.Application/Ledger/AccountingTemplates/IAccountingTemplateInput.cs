// <copyright file="IAccountingTemplateInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ledger.AccountingTemplates;

/// <summary>
/// The inputs the user gives to fill a template: the amount, the tax rate, the accounts bound to the parameters and the cost
/// center (Laravel "PreviewAccountingTemplateRequest").
/// </summary>
public interface IAccountingTemplateInput
{
    /// <summary>
    /// Gets the net amount.
    /// </summary>
    public decimal? Amount { get; }

    /// <summary>
    /// Gets the tax rate in percent.
    /// </summary>
    public decimal? TaxRate { get; }

    /// <summary>
    /// Gets the accounts bound to the account parameters: the parameter key and the account identifier or code.
    /// </summary>
    public IReadOnlyDictionary<string, string?>? Accounts { get; }

    /// <summary>
    /// Gets the cost center of the lines.
    /// </summary>
    public Guid? CostCenterId { get; }
}
