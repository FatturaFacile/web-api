// <copyright file="RfqLineWriter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.Domain.Buying.Requisitions;
using FatturaFacile.Domain.Buying.Rfqs;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Procurement.Rfqs;

/// <summary>
/// Writes the lines of an RFQ and books their quantity on the requisition lines they stand for (the line loops of the Laravel
/// "CreateRfqHandler" and "UpdateRfqHandler").
/// </summary>
/// <param name="lines">The RFQ line repository.</param>
/// <param name="requisitionLines">The requisition line repository.</param>
/// <param name="sourcing">The requisition side of the RFQs.</param>
/// <param name="tenants">The tenant provider.</param>
public sealed class RfqLineWriter(
    IRepository<RfqLine> lines,
    IRepository<PurchaseRequisitionLine> requisitionLines,
    RfqRequisitionSourcing sourcing,
    ITenantProvider tenants)
{
    private const string DefaultUom = "PCS";

    /// <summary>
    /// Adds the lines of a new RFQ.
    /// </summary>
    /// <param name="rfq">The RFQ.</param>
    /// <param name="inputs">The lines.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the lines are added and their quantity booked.</returns>
    public Task WriteAsync(Rfq rfq, IReadOnlyList<RfqLineInput> inputs, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(rfq);
        ArgumentNullException.ThrowIfNull(inputs);
        return WriteCoreAsync(rfq, inputs, cancellationToken);
    }

    /// <summary>
    /// Replaces the lines of a draft RFQ: the quantity booked by the old lines is released, the old lines are removed and the
    /// new ones are added and booked.
    /// </summary>
    /// <param name="rfq">The RFQ.</param>
    /// <param name="inputs">The new lines.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the lines are replaced.</returns>
    public Task ReplaceAsync(Rfq rfq, IReadOnlyList<RfqLineInput> inputs, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(rfq);
        ArgumentNullException.ThrowIfNull(inputs);
        return ReplaceCoreAsync(rfq, inputs, cancellationToken);
    }

    private static string Field(int index, string name) => "lines." + index.ToString(CultureInfo.InvariantCulture) + "." + name;

    private async Task ReplaceCoreAsync(Rfq rfq, IReadOnlyList<RfqLineInput> inputs, CancellationToken cancellationToken)
    {
        var old = await lines.ListAsync(l => l.RfqId == rfq.Id, cancellationToken).ConfigureAwait(false);
        await sourcing.ReleaseAsync(RfqRequisitionSourcing.QuantitiesOf(old), rfq.Id, cancellationToken).ConfigureAwait(false);
        foreach (var line in old)
        {
            lines.Remove(line);
        }

        await WriteCoreAsync(rfq, inputs, cancellationToken).ConfigureAwait(false);
    }

    private async Task WriteCoreAsync(Rfq rfq, IReadOnlyList<RfqLineInput> inputs, CancellationToken cancellationToken)
    {
        await EnsureSourcesExistAsync(inputs, cancellationToken).ConfigureAwait(false);
        var written = new List<RfqLine>();
        for (var index = 0; index < inputs.Count; index++)
        {
            var input = inputs[index];
            var quantity = decimal.Round(input.Quantity ?? 0m, 4, MidpointRounding.AwayFromZero);
            var line = new RfqLine(rfq.Id, index + 1, input.Description ?? string.Empty, quantity);
            line.AssignTenant(tenants.TenantId);
            line.SetDetails(new RfqLineDetails(
                input.SourceRequisitionLineId,
                input.ItemId,
                ProcurementInputs.Text(input.CustomItemCode),
                ProcurementInputs.Text(input.InternalSku),
                ProcurementInputs.Text(input.TechnicalSpecifications),
                ProcurementInputs.Text(input.Uom) ?? DefaultUom,
                input.TargetUnitPrice is { } target ? decimal.Round(target, 4, MidpointRounding.AwayFromZero) : null,
                input.RequestedDeliveryDate));
            await lines.AddAsync(line, cancellationToken).ConfigureAwait(false);
            written.Add(line);
        }

        await sourcing.LockAsync(RfqRequisitionSourcing.QuantitiesOf(written), cancellationToken).ConfigureAwait(false);
    }

    private async Task EnsureSourcesExistAsync(IReadOnlyList<RfqLineInput> inputs, CancellationToken cancellationToken)
    {
        var wanted = inputs.Where(i => i.SourceRequisitionLineId is not null).Select(i => i.SourceRequisitionLineId!.Value).Distinct().ToList();
        if (wanted.Count == 0)
        {
            return;
        }

        var known = (await requisitionLines.ListAsync(l => wanted.Contains(l.Id), cancellationToken).ConfigureAwait(false)).Select(l => l.Id).ToHashSet();
        for (var index = 0; index < inputs.Count; index++)
        {
            if (inputs[index].SourceRequisitionLineId is { } id && !known.Contains(id))
            {
                throw ProcurementErrors.RuleViolation(Field(index, "source_requisition_line_id"), "The selected source requisition line id is invalid.");
            }
        }
    }
}
