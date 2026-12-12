// <copyright file="GetDeliveryNoteGraphQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.Inventory.Traceability;

/// <summary>
/// Handles <see cref="GetDeliveryNoteGraphQuery"/>: the graph of the lot of the first serial number shipped on the delivery note, with
/// the delivery note as its root. A delivery note without serial numbers of a lot gives a graph of the delivery note alone, because
/// its lines carry no batch number here.
/// </summary>
/// <param name="deliveryNotes">The delivery notes.</param>
/// <param name="serials">The serial numbers.</param>
/// <param name="lots">The stock lots.</param>
/// <param name="contacts">The contacts.</param>
/// <param name="lotGraphs">The lot graph builder.</param>
public sealed class GetDeliveryNoteGraphQueryHandler(
    IRepository<DeliveryNote> deliveryNotes,
    IRepository<StockSerialNumber> serials,
    IRepository<StockLot> lots,
    IRepository<Contact> contacts,
    LotGraphBuilder lotGraphs)
    : IRequestHandler<GetDeliveryNoteGraphQuery, LotGraphDto>
{
    private const string NoteNodeType = "delivery_note";

    /// <inheritdoc/>
    public Task<LotGraphDto> Handle(GetDeliveryNoteGraphQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<LotGraphDto> HandleCoreAsync(GetDeliveryNoteGraphQuery query, CancellationToken cancellationToken)
    {
        var note = await deliveryNotes.GetByIdAsync(query.Id, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For(nameof(DeliveryNote), query.Id);
        var customer = await contacts.GetByIdAsync(note.ContactId, cancellationToken).ConfigureAwait(false);
        var shipped = (await serials.ListAsync(s => s.SalesDeliveryNoteId == note.Id && s.LotId != null, cancellationToken).ConfigureAwait(false))
            .OrderBy(s => s.SerialNumber, StringComparer.Ordinal)
            .ToList();
        var direction = string.Equals(query.Direction, LotGraphBuilder.Both, StringComparison.Ordinal) ? LotGraphBuilder.Both : LotGraphBuilder.Backward;
        var root = new LotGraphRootDto(note.Id, "ddt:" + note.Id, NoteNodeType, note.DdtNumber, note.DdtNumber, Sku: null, customer?.DisplayName ?? "DDT", StockLot.ComplianceReleased);
        var lotId = shipped.Count > 0 ? shipped[0].LotId : null;
        var lot = lotId is { } id ? await lots.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) : null;
        if (lot is not null)
        {
            var graph = await lotGraphs.BuildAsync(lot, direction, cancellationToken).ConfigureAwait(false);
            return graph with { Root = root, Summary = graph.Summary with { AffectedCustomersCount = 1, AffectedDdtsCount = 1 } };
        }

        var node = new LotGraphNodeDto
        {
            Id = root.NodeId,
            EntityId = note.Id.ToString(),
            NodeType = NoteNodeType,
            Direction = LotGraphNodeDto.RootDirection,
            Level = 0,
            Label = note.DdtNumber,
            Sublabel = customer?.DisplayName ?? "DDT",
            Date = note.Date,
            DocumentNumber = note.DdtNumber,
        };
        return new LotGraphDto(root, query.Direction ?? LotGraphBuilder.Backward, [node], [], new LotGraphSummaryDto(1, 0, 0, 0, 0, 0, 0, 0, 1, 1, 0, 0, 0));
    }
}
