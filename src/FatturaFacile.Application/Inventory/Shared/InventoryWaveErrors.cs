// <copyright file="InventoryWaveErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.Inventory.Shared;

/// <summary>
/// The refusals of the picking waves and the weighbridge. The code of each error is also the suffix of its translation key "problems.{code}".
/// </summary>
public static class InventoryWaveErrors
{
    /// <summary>The code of the refusal of a staging bin that is not a staging or shipping bin of the warehouse.</summary>
    public const string StagingBinInvalid = "inventory_wave_staging_bin_invalid";

    /// <summary>The code of the refusal of a wave nothing can be picked for.</summary>
    public const string NothingToPick = "inventory_wave_nothing_to_pick";

    /// <summary>The code of the refusal to cancel a wave that is not released.</summary>
    public const string NotCancellable = "inventory_wave_not_cancellable";

    /// <summary>The code of the refusal to close a ticket that is closed already.</summary>
    public const string TicketClosed = "inventory_weighbridge_ticket_closed";

    /// <summary>The code of the refusal to use a stored tare the vehicle does not have.</summary>
    public const string NoStoredTare = "inventory_weighbridge_no_stored_tare";

    /// <summary>The code of the refusal of a weighing without weight.</summary>
    public const string WeightMissing = "inventory_weighbridge_weight_missing";

    /// <summary>The code of the refusal to bill a ticket that is not closed.</summary>
    public const string NotBillable = "inventory_weighbridge_not_billable";

    /// <summary>The code of the refusal to bill on an invoiced delivery note.</summary>
    public const string DeliveryNoteInvoiced = "inventory_weighbridge_delivery_note_invoiced";

    /// <summary>The code of the refusal to bill in cubic metres without density.</summary>
    public const string DensityMissing = "inventory_weighbridge_density_missing";

    /// <summary>
    /// Creates the refusal of a staging bin that is not a staging or shipping bin of the wave warehouse.
    /// </summary>
    /// <returns>The error (422).</returns>
    public static FieldRuleViolationException BadStagingBin() =>
        new(StagingBinInvalid, "staging_bin_id", "The staging bin must be a staging or shipping bin of the wave warehouse.");

    /// <summary>
    /// Creates the refusal of a wave nothing can be picked for.
    /// </summary>
    /// <param name="warehouse">The warehouse name.</param>
    /// <returns>The error (422).</returns>
    public static BusinessRuleViolationException NothingToPickForOrders(string warehouse) =>
        new(
            NothingToPick,
            string.Format(CultureInfo.InvariantCulture, "Nothing of these sales orders can be picked from warehouse [{0}].", warehouse),
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["warehouse"] = warehouse });

    /// <summary>
    /// Creates the refusal to cancel a wave that is not released.
    /// </summary>
    /// <param name="status">The status of the wave.</param>
    /// <returns>The error (422).</returns>
    public static BusinessRuleViolationException WaveNotCancellable(string status) =>
        new(
            NotCancellable,
            string.Format(CultureInfo.InvariantCulture, "A wave in status [{0}] cannot be cancelled.", status),
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["status"] = status });

    /// <summary>
    /// Creates the refusal to close a ticket that is closed already.
    /// </summary>
    /// <returns>The error (422).</returns>
    public static BusinessRuleViolationException AlreadyClosed() => new(TicketClosed, "This ticket is already closed.");

    /// <summary>
    /// Creates the refusal to use a stored tare the vehicle does not have.
    /// </summary>
    /// <returns>The error (422).</returns>
    public static BusinessRuleViolationException NoTare() => new(NoStoredTare, "This vehicle has no stored tare.");

    /// <summary>
    /// Creates the refusal of a weighing that has neither a weight nor a device reading.
    /// </summary>
    /// <returns>The error (422).</returns>
    public static BusinessRuleViolationException NoWeight() => new(WeightMissing, "A weighing needs a weight or a device reading.");

    /// <summary>
    /// Creates the refusal to bill a ticket that is not closed.
    /// </summary>
    /// <returns>The error (422).</returns>
    public static BusinessRuleViolationException CannotBill() => new(NotBillable, "Only a closed, unbilled ticket can be billed.");

    /// <summary>
    /// Creates the refusal to bill a line of a delivery note that is invoiced.
    /// </summary>
    /// <returns>The error (422).</returns>
    public static BusinessRuleViolationException InvoicedNote() => new(DeliveryNoteInvoiced, "This delivery note is already invoiced.");

    /// <summary>
    /// Creates the refusal to bill in cubic metres without the density of the load.
    /// </summary>
    /// <returns>The error (422).</returns>
    public static BusinessRuleViolationException NoDensity() => new(DensityMissing, "Billing in m3 needs the density of the load.");
}
