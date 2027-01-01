// <copyright file="OrderApprovedRequisitionCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Budgeting.SpendControl;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Procurement.PurchaseOrders;
using FatturaFacile.Domain.Budgeting;
using FatturaFacile.Domain.Buying;
using FatturaFacile.Domain.Buying.Requisitions;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;
using Microsoft.Extensions.Logging;

namespace FatturaFacile.Application.Buying.Requisitions;

/// <summary>
/// Handles <see cref="OrderApprovedRequisitionCommand"/>: an approved requisition whose lines all name a suggested supplier
/// becomes one draft purchase order per supplier, at the estimated prices, and is "ordered". With a line without supplier,
/// or when an order is refused (supplier, catalogue entry, budget), nothing is created and the requisition stays approved
/// for manual sourcing.
/// </summary>
/// <param name="requisitions">The requisition repository.</param>
/// <param name="lineWriter">The requisition lines.</param>
/// <param name="writer">The purchase order writer.</param>
/// <param name="budgetControl">The spend lock.</param>
/// <param name="assembler">The DTO assembler.</param>
/// <param name="actingUser">Makes the requisition creator the creator of the orders.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="links">The links from requisition lines to the created orders.</param>
/// <param name="logger">The logger.</param>
[System.Diagnostics.CodeAnalysis.SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of one handler, injected.")]
public sealed partial class OrderApprovedRequisitionCommandHandler(
    IRepository<PurchaseRequisition> requisitions,
    RequisitionLineWriter lineWriter,
    PurchaseOrderWriter writer,
    IPurchaseBudgetControl budgetControl,
    RequisitionAssembler assembler,
    IActingUser actingUser,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork,
    IRepository<RequisitionDocumentLink> links,
    ILogger<OrderApprovedRequisitionCommandHandler> logger)
    : IRequestHandler<OrderApprovedRequisitionCommand, RequisitionDto?>
{
    private const int DefaultDeliveryDays = 14;

    /// <inheritdoc/>
    public Task<RequisitionDto?> Handle(OrderApprovedRequisitionCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    [LoggerMessage(Level = LogLevel.Warning, Message = "Approved requisition {RequisitionId} was not converted into purchase orders: {Reason}")]
    private static partial void LogNotConverted(ILogger logger, Guid requisitionId, string reason);

    private async Task<RequisitionDto?> HandleCoreAsync(OrderApprovedRequisitionCommand command, CancellationToken cancellationToken)
    {
        var requisition = await requisitions.GetByIdAsync(command.Id, cancellationToken).ConfigureAwait(false);
        if (requisition is null || !StatusMatch.Is(requisition.Status, RequisitionStatuses.Approved))
        {
            return null;
        }

        var lines = await lineWriter.ListAsync(requisition.Id, cancellationToken).ConfigureAwait(false);
        if (lines.Count == 0 || lines.Any(l => l.SuggestedSupplierId is null))
        {
            return null;
        }

        var transaction = await unitOfWork.BeginTransactionAsync(cancellationToken).ConfigureAwait(false);
        await using (transaction.ConfigureAwait(false))
        {
            try
            {
                using (actingUser.ActAs(requisition.CreatedBy ?? requisition.RequesterUserId))
                {
                    foreach (var group in lines.GroupBy(l => l.SuggestedSupplierId!.Value))
                    {
                        await CreateOrderAsync(requisition, group.Key, [.. group], cancellationToken).ConfigureAwait(false);
                    }
                }

                requisition.SetFlowStatus(RequisitionStatuses.Ordered, clock.UtcNow, locked: false);
                requisitions.Update(requisition);
                _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
                await transaction.CommitAsync(cancellationToken).ConfigureAwait(false);
            }
            catch (DomainException refused)
            {
                await transaction.RollbackAsync(cancellationToken).ConfigureAwait(false);
                unitOfWork.DiscardChanges();
                LogNotConverted(logger, command.Id, refused.Message);
                return null;
            }
        }

        await budgetControl.SyncAsync(requisition, cancellationToken).ConfigureAwait(false);
        return await assembler.AssembleAsync(requisition, withSteps: false, cancellationToken).ConfigureAwait(false);
    }

    private async Task CreateOrderAsync(PurchaseRequisition requisition, Guid supplierId, IReadOnlyList<PurchaseRequisitionLine> lines, CancellationToken cancellationToken)
    {
        var today = DateOnly.FromDateTime(clock.UtcNow);
        var input = new PurchaseOrderInput
        {
            SupplierId = new Optional<Guid?>(supplierId),
            OrderDate = new Optional<DateOnly?>(today),
            ExpectedDeliveryDate = new Optional<DateOnly?>(requisition.RequestedDeliveryDate ?? today.AddDays(DefaultDeliveryDays)),
            Currency = new Optional<string?>(requisition.Currency),
            Notes = new Optional<string?>($"Generated from requisition {requisition.RequisitionNumber}"),
            CostCenterId = new Optional<Guid?>(requisition.CostCenterId),
            ProjectId = new Optional<Guid?>(requisition.ProjectId),
            DepartmentId = new Optional<Guid?>(requisition.DepartmentId),
            PurchaseRequisitionId = new Optional<Guid?>(requisition.Id),
            Lines = new Optional<IReadOnlyList<PurchaseOrderLineInput>?>(
            [
                .. lines.Select(l => new PurchaseOrderLineInput
                {
                    Description = l.Description,
                    QuantityOrdered = l.Quantity,
                    UnitPrice = l.EstimatedUnitPrice,
                    Uom = l.UnitOfMeasure,
                    SupplierCatalogId = l.SupplierCatalogId,
                }),
            ]),
        };
        var order = await writer.CreateAsync(input, cancellationToken).ConfigureAwait(false);
        await budgetControl.CheckAsync(order, BudgetSpendStages.Create, cancellationToken).ConfigureAwait(false);
        foreach (var line in lines)
        {
            var link = new RequisitionDocumentLink(requisition.Id, line.Id, RequisitionDocumentLink.OrderTarget, order.Id, order.OrderNumber, line.Quantity);
            link.AssignTenant(requisition.TenantId);
            link.SetOrigin(targetLineId: null, requisition.CreatedBy ?? requisition.RequesterUserId);
            await links.AddAsync(link, cancellationToken).ConfigureAwait(false);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }
}
