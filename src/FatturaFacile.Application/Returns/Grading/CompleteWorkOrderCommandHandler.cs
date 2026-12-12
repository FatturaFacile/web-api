// <copyright file="CompleteWorkOrderCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Returns.Common;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Returns;
using MediatR;

namespace FatturaFacile.Application.Returns.Grading;

/// <summary>
/// Handles <see cref="CompleteWorkOrderCommand"/> (Laravel "ReturnGradingService::completeWorkOrder"): the work order moves to the
/// status sent (completed by default), the unit cost becomes the devalued cost plus the cost of the reconditioning, and the unit is
/// available again unless the request says otherwise.
/// </summary>
/// <param name="items">The refurbished items.</param>
/// <param name="assembler">The assembler of the views.</param>
/// <param name="events">The document events.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CompleteWorkOrderCommandHandler(IRepository<RefurbishedItem> items, GradingAssembler assembler, IDocumentEventRecorder events, IUnitOfWork unitOfWork)
    : IRequestHandler<CompleteWorkOrderCommand, RefurbishedItemDto>
{
    /// <summary>The name of the document type of the events of a refurbished item.</summary>
    public const string EventType = "refurbished_item";

    /// <inheritdoc/>
    public Task<RefurbishedItemDto> Handle(CompleteWorkOrderCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static decimal Round(decimal value, int digits) => Math.Round(value, digits, MidpointRounding.AwayFromZero);

    private async Task<RefurbishedItemDto> HandleCoreAsync(CompleteWorkOrderCommand command, CancellationToken cancellationToken)
    {
        var item = await items.GetByIdAsync(command.Id, cancellationToken).ConfigureAwait(false) ?? throw ReturnsErrors.RefurbishedItem();
        var refurbishmentCost = Round(command.RefurbishmentCost.Value ?? item.RefurbishmentCost, 4);
        var newUnitCost = Round((item.OriginalCost * (1m - (item.DevaluationPercent / 100m))) + refurbishmentCost, 4);
        var suggested = Round(command.SuggestedSalePrice.Value ?? item.SuggestedSalePrice, 4);

        item.SetWorkOrder(
            command.WorkOrderStatus.Value ?? RefurbishedWorkOrderStatuses.Completed,
            command.WorkOrderSteps.Value is { } steps ? GradingJson.Write(steps, GradingJson.EmptyList) : item.WorkOrderStepsJson);
        item.SetCosts(item.OriginalCost, item.DevaluationPercent, refurbishmentCost, newUnitCost, suggested);
        item.SetAvailable(command.IsAvailable.Value ?? true);
        if (command.Notes.Value is { } notes)
        {
            item.SetNotes(notes);
        }

        items.Update(item);
        await events.RecordAsync(EventType, item.Id, "refurbished_work_order_completed", payload: null, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return (await assembler.BuildItemsAsync([item], cancellationToken).ConfigureAwait(false))[0];
    }
}
