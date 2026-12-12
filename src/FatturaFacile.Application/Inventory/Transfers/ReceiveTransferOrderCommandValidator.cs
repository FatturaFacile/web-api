// <copyright file="ReceiveTransferOrderCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.Inventory.Transfers;

/// <summary>
/// Validates <see cref="ReceiveTransferOrderCommand"/>.
/// </summary>
public sealed class ReceiveTransferOrderCommandValidator : AbstractValidator<ReceiveTransferOrderCommand>
{
    private const int MaxLines = 500;

    private readonly IRepository<TransferOrderLine> _orderLines;
    private readonly IRepository<WarehouseBin> _bins;

    /// <summary>
    /// Initializes a new instance of the <see cref="ReceiveTransferOrderCommandValidator"/> class.
    /// </summary>
    /// <param name="orderLines">The lines of the transfer orders.</param>
    /// <param name="bins">The bins.</param>
    public ReceiveTransferOrderCommandValidator(IRepository<TransferOrderLine> orderLines, IRepository<WarehouseBin> bins)
    {
        ArgumentNullException.ThrowIfNull(orderLines);
        ArgumentNullException.ThrowIfNull(bins);
        _orderLines = orderLines;
        _bins = bins;
        _ = RuleFor(c => c.Lines.Value)
            .Must(lines => lines is null || lines.Count <= MaxLines)
            .WithMessage($"The lines field must not have more than {MaxLines.ToString(CultureInfo.InvariantCulture)} items.")
            .OverridePropertyName("lines");
        this.NotNullWhenSent(c => c.Final, "final", "true or false");
        _ = RuleFor(c => c).CustomAsync(ValidateLinesAsync);
    }

    private static string Missing(string path) => $"The {InventoryRules.Label(path)} field is required.";

    private static string Invalid(string path) => $"The selected {InventoryRules.Label(path)} is invalid.";

    private async Task ValidateLinesAsync(ReceiveTransferOrderCommand command, ValidationContext<ReceiveTransferOrderCommand> context, CancellationToken cancellationToken)
    {
        if (command.Lines.Value is not { Count: > 0 } lines)
        {
            return;
        }

        var lineIds = lines.Where(l => l.LineId.Value is not null).Select(l => l.LineId.Value!.Value).Distinct().ToArray();
        var binIds = lines.Where(l => l.DestinationBinId.Value is not null).Select(l => l.DestinationBinId.Value!.Value).Distinct().ToArray();
        var knownLines = (await _orderLines.ListAsync(l => lineIds.Contains(l.Id), cancellationToken).ConfigureAwait(false)).Select(l => l.Id).ToHashSet();
        var knownBins = (await _bins.ListAsync(b => binIds.Contains(b.Id), cancellationToken).ConfigureAwait(false)).Select(b => b.Id).ToHashSet();
        var seen = new HashSet<Guid>();
        for (var index = 0; index < lines.Count; index++)
        {
            var prefix = "lines." + index.ToString(CultureInfo.InvariantCulture) + ".";
            var line = lines[index];
            if (line.LineId.Value is not { } lineId)
            {
                context.AddFailure(prefix + "line_id", Missing(prefix + "line_id"));
            }
            else if (!knownLines.Contains(lineId))
            {
                context.AddFailure(prefix + "line_id", Invalid(prefix + "line_id"));
            }
            else if (!seen.Add(lineId))
            {
                context.AddFailure(prefix + "line_id", $"The {InventoryRules.Label(prefix + "line_id")} field has a duplicate value.");
            }

            if (line.Quantity.Value is not { } quantity)
            {
                context.AddFailure(prefix + "quantity", Missing(prefix + "quantity"));
            }
            else if (quantity <= 0m)
            {
                context.AddFailure(prefix + "quantity", $"The {InventoryRules.Label(prefix + "quantity")} field must be greater than 0.");
            }

            if (line.DamagedQuantity.Value is < 0m)
            {
                context.AddFailure(prefix + "damaged_qty", $"The {InventoryRules.Label(prefix + "damaged_qty")} field must be at least 0.");
            }

            if (line.DiscrepancyReason.Value is { Length: > TransferOrderLine.ReasonMaxLength })
            {
                context.AddFailure(prefix + "discrepancy_reason", $"The {InventoryRules.Label(prefix + "discrepancy_reason")} field must not be greater than {TransferOrderLine.ReasonMaxLength.ToString(CultureInfo.InvariantCulture)} characters.");
            }

            if (line.DestinationBinId.Value is { } binId && !knownBins.Contains(binId))
            {
                context.AddFailure(prefix + "destination_bin_id", Invalid(prefix + "destination_bin_id"));
            }
        }
    }
}
