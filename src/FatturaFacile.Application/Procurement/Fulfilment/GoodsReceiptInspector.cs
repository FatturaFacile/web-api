// <copyright file="GoodsReceiptInspector.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Procurement.Fulfilment;

/// <summary>
/// Records the quality inspection of a goods receipt (Laravel "QualityInspectionService"): each line is inspected once, its
/// released quantity lies between zero and what still sits in quarantine, and the receipt status follows from the line
/// statuses (pending while a line waits, then passed, failed or conditional). The stock movement out of quarantine belongs to
/// the caller; the audit ledger is not ported (see the README).
/// </summary>
/// <param name="receipts">The goods receipts.</param>
/// <param name="lines">The lines of the goods receipts.</param>
/// <param name="context">The clock.</param>
public sealed class GoodsReceiptInspector(IRepository<PurchaseReceipt> receipts, IRepository<PurchaseReceiptLine> lines, FulfilmentContext context)
{
    private const string NoInspectionRequired = "This goods receipt does not require a quality inspection.";

    /// <summary>
    /// Records the inspection of a receipt; the changes are saved by the caller.
    /// </summary>
    /// <param name="receipt">The tracked receipt.</param>
    /// <param name="input">The validated outcome of the lines.</param>
    /// <param name="inspector">The inspector.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>All the lines of the receipt, inspected or not.</returns>
    /// <exception cref="Exceptions.RequestValidationException">The receipt needs no inspection, a result names a line of another receipt or an inspected line, or a quantity is out of range (422).</exception>
    public Task<IReadOnlyList<PurchaseReceiptLine>> InspectAsync(PurchaseReceipt receipt, InspectionInput input, Guid inspector, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(receipt);
        ArgumentNullException.ThrowIfNull(input);
        return InspectCoreAsync(receipt, input, inspector, cancellationToken);
    }

    private static string Position(int index) => (index + 1).ToString(CultureInfo.InvariantCulture);

    private static string Field(int index, string name) => "results." + index.ToString(CultureInfo.InvariantCulture) + "." + name;

    private async Task<IReadOnlyList<PurchaseReceiptLine>> InspectCoreAsync(PurchaseReceipt receipt, InspectionInput input, Guid inspector, CancellationToken cancellationToken)
    {
        if (!receipt.InspectionRequired)
        {
            throw ProcurementErrors.RuleViolation("inspection", NoInspectionRequired);
        }

        var all = await lines.ListAsync(l => l.PurchaseReceiptId == receipt.Id, cancellationToken).ConfigureAwait(false);
        var results = input.Results ?? [];
        for (var index = 0; index < results.Count; index++)
        {
            var result = results[index];
            var line = all.FirstOrDefault(l => l.Id == result.PurchaseReceiptLineId)
                ?? throw ProcurementErrors.RuleViolation(Field(index, "purchase_receipt_line_id"), $"Result {Position(index)} names a line of another receipt.");
            if (!line.IsInspectionPending)
            {
                throw ProcurementErrors.RuleViolation(Field(index, "purchase_receipt_line_id"), $"Result {Position(index)}: the line was already inspected.");
            }

            var inQuarantine = ProcurementDecimal.Round(line.InQuarantine, 4);
            var released = ProcurementDecimal.Round(result.QuantityReleased!.Value, 4);
            if (released < 0m || released > inQuarantine)
            {
                throw ProcurementErrors.RuleViolation(Field(index, "quantity_released"), $"Result {Position(index)}: between 0 and {ProcurementDecimal.Text(inQuarantine, 4)} can be released.");
            }

            _ = line.Inspect(released, result.Notes);
            lines.Update(line);
        }

        _ = receipt.RecordInspection([.. all.Select(l => l.InspectionStatus)], inspector, context.UtcNow);
        receipts.Update(receipt);
        return all;
    }
}
