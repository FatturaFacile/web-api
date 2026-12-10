// <copyright file="RecordInventoryCountBatchCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.Inventory.Counts;

/// <summary>
/// Validates <see cref="RecordInventoryCountBatchCommand"/>.
/// </summary>
public sealed class RecordInventoryCountBatchCommandValidator : AbstractValidator<RecordInventoryCountBatchCommand>
{
    private const int MaxEntries = 500;

    private readonly IRepository<InventoryCountLine> _lines;

    /// <summary>
    /// Initializes a new instance of the <see cref="RecordInventoryCountBatchCommandValidator"/> class.
    /// </summary>
    /// <param name="lines">The count lines.</param>
    public RecordInventoryCountBatchCommandValidator(IRepository<InventoryCountLine> lines)
    {
        ArgumentNullException.ThrowIfNull(lines);
        _lines = lines;
        this.MaxLength(c => c.DeviceId.Value, "device_id", InventoryCountEntry.DeviceMaxLength);
        _ = RuleFor(c => c.Entries.Value)
            .Must(entries => entries is { Count: > 0 })
            .WithMessage("The entries field is required.")
            .OverridePropertyName("entries");
        _ = RuleFor(c => c.Entries.Value)
            .Must(entries => entries is null || entries.Count <= MaxEntries)
            .WithMessage($"The entries field must not have more than {MaxEntries.ToString(CultureInfo.InvariantCulture)} items.")
            .OverridePropertyName("entries");
        _ = RuleFor(c => c).CustomAsync(ValidateEntriesAsync);
    }

    private static string Missing(string path) => $"The {InventoryRules.Label(path)} field is required.";

    private static void ValidateEntry(ValidationContext<RecordInventoryCountBatchCommand> context, string prefix, CountEntryInput entry, HashSet<Guid> knownLines)
    {
        if (entry.ClientEntryId.Value is null)
        {
            context.AddFailure(prefix + "client_entry_id", Missing(prefix + "client_entry_id"));
        }

        var linePath = prefix + "session_line_id";
        if (entry.SessionLineId.Value is not { } lineId)
        {
            context.AddFailure(linePath, Missing(linePath));
        }
        else if (!knownLines.Contains(lineId))
        {
            context.AddFailure(linePath, $"The selected {InventoryRules.Label(linePath)} is invalid.");
        }

        var quantityPath = prefix + "counted_quantity";
        if (entry.CountedQuantity.Value is not { } quantity)
        {
            context.AddFailure(quantityPath, Missing(quantityPath));
        }
        else if (quantity < 0m)
        {
            context.AddFailure(quantityPath, $"The {InventoryRules.Label(quantityPath)} field must be at least 0.");
        }

        if (entry.Notes.Value is { Length: > InventoryCountEntry.NotesMaxLength })
        {
            var notesPath = prefix + "notes";
            context.AddFailure(notesPath, $"The {InventoryRules.Label(notesPath)} field must not be greater than {InventoryCountEntry.NotesMaxLength.ToString(CultureInfo.InvariantCulture)} characters.");
        }
    }

    private async Task ValidateEntriesAsync(RecordInventoryCountBatchCommand command, ValidationContext<RecordInventoryCountBatchCommand> context, CancellationToken cancellationToken)
    {
        if (command.Entries.Value is not { Count: > 0 } entries)
        {
            return;
        }

        var lineIds = entries.Where(e => e.SessionLineId.Value is not null).Select(e => e.SessionLineId.Value!.Value).Distinct().ToArray();
        var known = (await _lines.ListAsync(l => lineIds.Contains(l.Id), cancellationToken).ConfigureAwait(false)).Select(l => l.Id).ToHashSet();
        for (var index = 0; index < entries.Count; index++)
        {
            ValidateEntry(context, "entries." + index.ToString(CultureInfo.InvariantCulture) + ".", entries[index], known);
        }
    }
}
