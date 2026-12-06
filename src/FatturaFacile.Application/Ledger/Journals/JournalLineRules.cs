// <copyright file="JournalLineRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.Ledger.Journals;

/// <summary>
/// The rules of the lines of a journal request (Laravel "lines.*" rules of "StoreJournalEntryRequest" and "StoreRecurringJournalRequest",
/// with the competence date pairs of "ValidatesCompetenceDates"). The messages are the English messages of Laravel.
/// </summary>
public static class JournalLineRules
{
    /// <summary>
    /// Gets the partner types of a line.
    /// </summary>
    public static IReadOnlyList<string> PartnerTypes { get; } = ["customer", "supplier", "employee"];

    /// <summary>
    /// Checks the lines of a request and adds a failure for every broken rule.
    /// </summary>
    /// <typeparam name="T">The type of the request.</typeparam>
    /// <param name="lines">The lines.</param>
    /// <param name="minimum">The least number of lines.</param>
    /// <param name="maximum">The greatest number of lines, if any.</param>
    /// <param name="withPartners">Whether the lines carry a partner, a project and competence dates (a journal) or not (a template).</param>
    /// <param name="accounts">The account repository.</param>
    /// <param name="costCenters">The cost center repository.</param>
    /// <param name="profitCenters">The profit center repository.</param>
    /// <param name="context">The validation context.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the lines are checked.</returns>
    [SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The rules of a line list read the data of its references.")]
    public static Task ValidateAsync<T>(
        IReadOnlyList<JournalLineRequest>? lines,
        int minimum,
        int? maximum,
        bool withPartners,
        IRepository<LedgerAccount> accounts,
        IRepository<CostCenter> costCenters,
        IRepository<ProfitCenter> profitCenters,
        ValidationContext<T> context,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(accounts);
        ArgumentNullException.ThrowIfNull(costCenters);
        ArgumentNullException.ThrowIfNull(profitCenters);
        ArgumentNullException.ThrowIfNull(context);
        return ValidateCoreAsync(lines, minimum, maximum, withPartners, accounts, costCenters, profitCenters, context, cancellationToken);
    }

    [SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The rules of a line list read the data of its references.")]
    private static async Task ValidateCoreAsync<T>(
        IReadOnlyList<JournalLineRequest>? lines,
        int minimum,
        int? maximum,
        bool withPartners,
        IRepository<LedgerAccount> accounts,
        IRepository<CostCenter> costCenters,
        IRepository<ProfitCenter> profitCenters,
        ValidationContext<T> context,
        CancellationToken cancellationToken)
    {
        if (lines is null || lines.Count == 0)
        {
            context.AddFailure("lines", "The lines field is required.");
            return;
        }

        if (lines.Count < minimum)
        {
            context.AddFailure("lines", $"The lines field must have at least {minimum.ToString(CultureInfo.InvariantCulture)} items.");
        }

        if (maximum is { } most && lines.Count > most)
        {
            context.AddFailure("lines", $"The lines field must not have more than {most.ToString(CultureInfo.InvariantCulture)} items.");
        }

        var accountIds = await ExistingAsync(lines.Select(l => l.AccountId), ids => accounts.ListAsync(a => ids.Contains(a.Id), cancellationToken), a => a.Id).ConfigureAwait(false);
        var costCenterIds = await ExistingAsync(lines.Select(l => l.CostCenterId), ids => costCenters.ListAsync(c => ids.Contains(c.Id), cancellationToken), c => c.Id).ConfigureAwait(false);
        var profitCenterIds = await ExistingAsync(lines.Select(l => l.ProfitCenterId), ids => profitCenters.ListAsync(p => ids.Contains(p.Id), cancellationToken), p => p.Id).ConfigureAwait(false);
        for (var index = 0; index < lines.Count; index++)
        {
            var prefix = "lines." + index.ToString(CultureInfo.InvariantCulture) + ".";
            var line = lines[index];
            ValidateAccount(line, prefix, accountIds, context);
            ValidateAmount(line.DebitAmount, line.CreditAmount, prefix + "debit_amount", prefix + "credit_amount", context);
            ValidateAmount(line.CreditAmount, line.DebitAmount, prefix + "credit_amount", prefix + "debit_amount", context);
            if (line.Description is { Length: > JournalTypes.LineDescriptionMaxLength })
            {
                context.AddFailure(prefix + "description", $"The {Label(prefix + "description")} field must not be greater than {JournalTypes.LineDescriptionMaxLength.ToString(CultureInfo.InvariantCulture)} characters.");
            }

            ValidateExists(line.CostCenterId, costCenterIds, prefix + "cost_center_id", context);
            ValidateExists(line.ProfitCenterId, profitCenterIds, prefix + "profit_center_id", context);
            if (withPartners)
            {
                ValidatePartners(line, prefix, context);
            }
        }
    }

    private static string Label(string key) => key.Replace('_', ' ');

    private static async Task<HashSet<Guid>> ExistingAsync<TEntity>(
        IEnumerable<Guid?> candidates,
        Func<List<Guid>, Task<IReadOnlyList<TEntity>>> load,
        Func<TEntity, Guid> key)
    {
        var ids = candidates.Where(c => c is not null).Select(c => c!.Value).Distinct().ToList();
        return ids.Count == 0 ? [] : [.. (await load(ids).ConfigureAwait(false)).Select(key)];
    }

    private static void ValidateAccount<T>(JournalLineRequest line, string prefix, HashSet<Guid> known, ValidationContext<T> context)
    {
        var key = prefix + "account_id";
        if (line.AccountId is not { } id)
        {
            context.AddFailure(key, $"The {Label(key)} field is required.");
        }
        else if (!known.Contains(id))
        {
            context.AddFailure(key, $"The selected {Label(key)} is invalid.");
        }
    }

    private static void ValidateAmount<T>(decimal? value, decimal? other, string key, string otherKey, ValidationContext<T> context)
    {
        if (value is null && other is null)
        {
            context.AddFailure(key, $"The {Label(key)} field is required when {Label(otherKey)} is not present.");
        }
        else if (value < 0m)
        {
            context.AddFailure(key, $"The {Label(key)} field must be at least 0.");
        }
    }

    private static void ValidateExists<T>(Guid? id, HashSet<Guid> known, string key, ValidationContext<T> context)
    {
        if (id is { } value && !known.Contains(value))
        {
            context.AddFailure(key, $"The selected {Label(key)} is invalid.");
        }
    }

    private static void ValidatePartners<T>(JournalLineRequest line, string prefix, ValidationContext<T> context)
    {
        if (line.PartnerType is not null && !PartnerTypes.Contains(line.PartnerType, StringComparer.Ordinal))
        {
            context.AddFailure(prefix + "partner_type", $"The selected {Label(prefix + "partner_type")} is invalid.");
        }

        var hasStart = line.CompetenceStartDate is not null;
        var hasEnd = line.CompetenceEndDate is not null;
        if (hasStart && !hasEnd)
        {
            context.AddFailure(prefix + "competence_end_date", "Both competence start and end dates must be provided together.");
        }
        else if (hasEnd && !hasStart)
        {
            context.AddFailure(prefix + "competence_start_date", "Both competence start and end dates must be provided together.");
        }
        else if (hasStart && line.CompetenceEndDate < line.CompetenceStartDate)
        {
            context.AddFailure(prefix + "competence_end_date", "The competence end date must be on or after the start date.");
        }
    }
}
