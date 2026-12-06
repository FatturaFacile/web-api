// <copyright file="AccountingTemplateLine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Ledger;

/// <summary>
/// A line of an accounting template.
/// </summary>
/// <param name="Account">The account: a placeholder ("$key") the user binds, or an account code or identifier.</param>
/// <param name="Side">The side, see <see cref="AccountingTemplateRules.Sides"/>.</param>
/// <param name="Amount">The amount the line carries, see <see cref="AccountingTemplateRules.AmountKinds"/>.</param>
/// <param name="Description">The line description, when any.</param>
public sealed record AccountingTemplateLine(string Account, string Side, string Amount, string? Description = null)
{
    /// <summary>
    /// Gets the key the account of the line is bound under: the placeholder without its "$".
    /// </summary>
    public string AccountKey => Account.TrimStart('$');

    /// <summary>
    /// Gets a value indicating whether the account is a placeholder the user binds.
    /// </summary>
    public bool IsPlaceholder => Account is ['$', ..];

    /// <summary>
    /// Gets a value indicating whether the line debits its account.
    /// </summary>
    public bool IsDebit => string.Equals(Side, AccountingTemplateRules.Debit, StringComparison.Ordinal);
}
