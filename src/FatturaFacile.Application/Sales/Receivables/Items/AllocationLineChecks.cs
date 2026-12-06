// <copyright file="AllocationLineChecks.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.Receivables;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using FluentValidation;

namespace FatturaFacile.Application.Sales.Receivables.Items;

/// <summary>
/// Validates the lines of the allocate request.
/// </summary>
public static class AllocationLineChecks
{
    /// <summary>
    /// The longest reference.
    /// </summary>
    public const int ReferenceMaxLength = 100;

    /// <summary>
    /// The longest notes.
    /// </summary>
    public const int NotesMaxLength = 2000;

    private static readonly string[] Types = [.. Enum.GetValues<AllocationType>().Select(t => t.ToWire())];

    /// <summary>
    /// Validates every line and reports the failures on the "allocations.N.field" keys.
    /// </summary>
    /// <typeparam name="T">The validated type.</typeparam>
    /// <param name="lines">The lines.</param>
    /// <param name="context">The validation context.</param>
    /// <param name="items">The receivable item repository (tenant scoped).</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the lines are checked.</returns>
    public static Task ValidateAsync<T>(IReadOnlyList<AllocationLineInput> lines, ValidationContext<T> context, IRepository<ReceivableOpenItem> items, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(lines);
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(items);
        return ValidateCoreAsync(lines, context, items, cancellationToken);
    }

    private static async Task ValidateCoreAsync<T>(IReadOnlyList<AllocationLineInput> lines, ValidationContext<T> context, IRepository<ReceivableOpenItem> items, CancellationToken cancellationToken)
    {
        var ids = lines.Where(l => l.ReceivableItemId is not null).Select(l => l.ReceivableItemId!.Value).Distinct().ToList();
        var known = (await items.ListAsync(i => ids.Contains(i.Id), cancellationToken).ConfigureAwait(false)).Select(i => i.Id).ToHashSet();
        for (var index = 0; index < lines.Count; index++)
        {
            var key = "allocations." + index.ToString(CultureInfo.InvariantCulture);
            var line = lines[index];
            CheckItem(context, key, line.ReceivableItemId, known);
            CheckType(context, key, line.Type);
            CheckAmount(context, key, line.Amount);
            if (line.ValueDate is null)
            {
                context.AddFailure(key + ".value_date", "The allocations value date field is required.");
            }

            CheckLength(context, key + ".reference", line.Reference, ReferenceMaxLength);
            CheckLength(context, key + ".notes", line.Notes, NotesMaxLength);
        }
    }

    private static void CheckItem<T>(ValidationContext<T> context, string key, Guid? itemId, HashSet<Guid> known)
    {
        if (itemId is not { } id)
        {
            context.AddFailure(key + ".receivable_item_id", "The allocations receivable item id field is required.");
        }
        else if (!known.Contains(id))
        {
            context.AddFailure(key + ".receivable_item_id", "The selected allocations receivable item id is invalid.");
        }
    }

    private static void CheckType<T>(ValidationContext<T> context, string key, string? type)
    {
        if (string.IsNullOrWhiteSpace(type))
        {
            context.AddFailure(key + ".type", "The allocations type field is required.");
        }
        else if (!Types.Contains(type.Trim(), StringComparer.Ordinal))
        {
            context.AddFailure(key + ".type", "The selected allocations type is invalid.");
        }
    }

    private static void CheckAmount<T>(ValidationContext<T> context, string key, decimal? amount)
    {
        if (amount is not { } value)
        {
            context.AddFailure(key + ".amount", "The allocations amount field is required.");
        }
        else if (value <= 0m)
        {
            context.AddFailure(key + ".amount", "The allocations amount field must be greater than 0.");
        }
        else if (decimal.Round(value, 2, MidpointRounding.AwayFromZero) != value)
        {
            context.AddFailure(key + ".amount", "The allocations amount field must have 0-2 decimal places.");
        }
    }

    private static void CheckLength<T>(ValidationContext<T> context, string key, string? value, int max)
    {
        if (value is not null && value.Length > max)
        {
            context.AddFailure(key, "The allocations field must not be greater than " + max.ToString(CultureInfo.InvariantCulture) + " characters.");
        }
    }
}
