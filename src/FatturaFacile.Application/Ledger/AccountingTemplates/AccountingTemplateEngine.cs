// <copyright file="AccountingTemplateEngine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Ledger.AccountingTemplates;

/// <summary>
/// Turns a parametric template and the inputs of the user into journal lines (Laravel "AccountingTemplateService::preview"):
/// the tax is the net amount times the rate, rounded half up to four decimals, and every account is resolved in the chart of the
/// tenant by identifier or code.
/// </summary>
/// <param name="accounts">The account repository.</param>
public sealed class AccountingTemplateEngine(IRepository<LedgerAccount> accounts)
{
    private const int AmountScale = 4;
    private const int WorkingScale = 8;
    private const string AmountFormat = "F4";
    private const decimal HalfUnit = 0.00005m;

    /// <summary>
    /// Truncates a number to a number of decimals, like the "bc" functions of PHP.
    /// </summary>
    /// <param name="value">The value.</param>
    /// <param name="scale">The number of decimals.</param>
    /// <returns>The truncated value.</returns>
    public static decimal Truncate(decimal value, int scale)
    {
        var factor = (decimal)Math.Pow(10, scale);
        return Math.Truncate(value * factor) / factor;
    }

    /// <summary>
    /// Computes the lines of a template for the inputs; nothing is written.
    /// </summary>
    /// <param name="template">The template.</param>
    /// <param name="input">The inputs of the user.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The lines and their totals.</returns>
    /// <exception cref="Exceptions.RequestValidationException">A parameter is missing or an account is unknown.</exception>
    public Task<AccountingTemplatePreviewDto> PreviewAsync(AccountingTemplate template, IAccountingTemplateInput input, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(template);
        ArgumentNullException.ThrowIfNull(input);
        return PreviewCoreAsync(template, input, cancellationToken);
    }

    private static IReadOnlyDictionary<string, decimal> Amounts(AccountingTemplate template, IAccountingTemplateInput input)
    {
        var net = Truncate(input.Amount ?? 0m, AmountScale);
        if (net <= 0m)
        {
            throw AccountingTemplateErrors.AmountRequired();
        }

        var hasRate = template.HasRate;
        if (hasRate && input.TaxRate is null)
        {
            throw AccountingTemplateErrors.RateRequired();
        }

        var tax = hasRate
            ? Truncate(Truncate(Truncate(net * input.TaxRate!.Value, WorkingScale) / 100m, WorkingScale) + HalfUnit, AmountScale)
            : 0m;
        return new Dictionary<string, decimal>(StringComparer.Ordinal)
        {
            [AccountingTemplateRules.NetAmount] = net,
            [AccountingTemplateRules.TaxAmount] = tax,
            [AccountingTemplateRules.GrossAmount] = net + tax,
        };
    }

    private static string Format(decimal value) => value.ToString(AmountFormat, CultureInfo.InvariantCulture);

    private static LedgerAccount? Find(IReadOnlyList<LedgerAccount> candidates, string reference) =>
        candidates.FirstOrDefault(a => string.Equals(a.AccountCode, reference, StringComparison.Ordinal))
        ?? (Guid.TryParse(reference, out var id) ? candidates.FirstOrDefault(a => a.Id == id) : null);

    private async Task<AccountingTemplatePreviewDto> PreviewCoreAsync(AccountingTemplate template, IAccountingTemplateInput input, CancellationToken cancellationToken)
    {
        var amounts = Amounts(template, input);
        var lines = template.Lines;
        var resolved = await ResolveAccountsAsync(lines, input.Accounts, cancellationToken).ConfigureAwait(false);
        var rows = new List<AccountingTemplatePreviewLineDto>();
        var debit = 0m;
        var credit = 0m;
        for (var index = 0; index < lines.Count; index++)
        {
            var line = lines[index];
            var value = amounts.GetValueOrDefault(line.Amount);
            if (value <= 0m)
            {
                continue;
            }

            var account = resolved[line.AccountKey];
            debit += line.IsDebit ? value : 0m;
            credit += line.IsDebit ? 0m : value;
            rows.Add(new AccountingTemplatePreviewLineDto(
                rows.Count + 1,
                account.Id,
                account.AccountCode,
                account.Name,
                Format(line.IsDebit ? value : 0m),
                Format(line.IsDebit ? 0m : value),
                line.Description,
                input.CostCenterId,
                index + 1));
        }

        return new AccountingTemplatePreviewDto(rows, Format(debit), Format(credit), Format(debit - credit), debit == credit && debit > 0m);
    }

    private async Task<Dictionary<string, LedgerAccount>> ResolveAccountsAsync(
        IReadOnlyList<AccountingTemplateLine> lines,
        IReadOnlyDictionary<string, string?>? given,
        CancellationToken cancellationToken)
    {
        var references = new Dictionary<string, string?>(StringComparer.Ordinal);
        foreach (var line in lines)
        {
            if (!references.ContainsKey(line.AccountKey))
            {
                references[line.AccountKey] = line.IsPlaceholder ? given?.GetValueOrDefault(line.AccountKey) : line.Account;
            }
        }

        var wanted = references.Values.Where(r => !string.IsNullOrEmpty(r)).Select(r => r).Distinct(StringComparer.Ordinal).ToList();
        var ids = wanted.Select(r => Guid.TryParse(r, out var id) ? id : Guid.Empty).Where(id => id != Guid.Empty).ToList();
        var candidates = wanted.Count == 0
            ? []
            : await accounts.ListAsync(a => wanted.Contains(a.AccountCode) || ids.Contains(a.Id), cancellationToken).ConfigureAwait(false);
        var resolved = new Dictionary<string, LedgerAccount>(StringComparer.Ordinal);
        var unknown = new List<string>();
        foreach (var (key, reference) in references)
        {
            var account = string.IsNullOrEmpty(reference) ? null : Find(candidates, reference);
            if (account is null)
            {
                unknown.Add(key);
            }
            else
            {
                resolved[key] = account;
            }
        }

        return unknown.Count == 0 ? resolved : throw AccountingTemplateErrors.UnknownAccounts(unknown);
    }
}
