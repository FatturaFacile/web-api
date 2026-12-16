// <copyright file="SubmitVlmRequestCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Application.Wms.Common;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;
using FluentValidation;

namespace FatturaFacile.Application.Wms.VlmRequests;

/// <summary>
/// Validates <see cref="SubmitVlmRequestCommand"/>, worded like the Laravel "VlmSubmitRequest".
/// </summary>
public sealed class SubmitVlmRequestCommandValidator : AbstractValidator<SubmitVlmRequestCommand>
{
    private const int BayMin = 1;
    private const int BayMax = 99;

    /// <summary>
    /// Initializes a new instance of the <see cref="SubmitVlmRequestCommandValidator"/> class.
    /// </summary>
    /// <param name="items">The stock items.</param>
    /// <param name="lots">The lots.</param>
    public SubmitVlmRequestCommandValidator(IRepository<StockItem> items, IRepository<StockLot> lots)
    {
        ArgumentNullException.ThrowIfNull(items);
        ArgumentNullException.ThrowIfNull(lots);
        this.Check((command, failures) =>
        {
            ContractRules.OneOf(failures, "request_type", command.RequestType, Presence.Required, WmsVlmRequestTypes.All);
            ContractRules.Text(failures, "tray_code", command.TrayCode, Presence.Required, VlmRequest.CodeMaxLength);
            WmsRules.WholeNumberRange(failures, "bay", command.Bay, Presence.Optional, (BayMin, BayMax));
            ContractRules.Text(failures, "position_code", command.PositionCode, Presence.Optional, VlmRequest.CodeMaxLength);
            CheckQuantity(failures, command);
        });
        this.CheckLookups(async (command, failures, cancellationToken) =>
        {
            if (command.StockItemId.Value is { } item && !await items.AnyAsync(i => i.Id == item, cancellationToken).ConfigureAwait(false))
            {
                ContractRules.Add(failures, "stock_item_id", "The selected stock item id is invalid.");
            }

            if (command.LotId.Value is { } lot && !await lots.AnyAsync(l => l.Id == lot, cancellationToken).ConfigureAwait(false))
            {
                ContractRules.Add(failures, "lot_id", "The selected lot id is invalid.");
            }
        });
    }

    private static void CheckQuantity(ICollection<FluentValidation.Results.ValidationFailure> failures, SubmitVlmRequestCommand command)
    {
        var needed = string.Equals(command.RequestType.Value, WmsVlmRequestTypes.Pick, StringComparison.Ordinal) || string.Equals(command.RequestType.Value, WmsVlmRequestTypes.PutAway, StringComparison.Ordinal) || command.StockItemId.Value is not null;
        ContractRules.Amount(failures, "quantity", command.Quantity, needed ? Presence.Required : Presence.Optional, min: 0m, max: null, minExclusive: true);
    }
}
