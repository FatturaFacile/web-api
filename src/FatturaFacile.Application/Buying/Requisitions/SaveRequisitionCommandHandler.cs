// <copyright file="SaveRequisitionCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Budgeting.SpendControl;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Budgeting;
using FatturaFacile.Domain.Buying.Requisitions;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.Buying.Requisitions;

/// <summary>
/// Handles <see cref="SaveRequisitionCommand"/> (Laravel "CreatePurchaseRequisitionHandler" and
/// "UpdatePurchaseRequisitionHandler"): numbers the requisition on the gapless series, writes the header and the lines and
/// stores the estimated total.
/// </summary>
/// <param name="requisitions">The requisition repository.</param>
/// <param name="lineWriter">The line writer.</param>
/// <param name="sequence">The document number series.</param>
/// <param name="events">The document timeline.</param>
/// <param name="access">The authorization rules.</param>
/// <param name="assembler">The DTO assembler.</param>
/// <param name="tenants">The tenant provider.</param>
/// <param name="clock">The clock.</param>
/// <param name="budgetControl">The spend lock and commitment sync.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SaveRequisitionCommandHandler(
    IRepository<PurchaseRequisition> requisitions,
    RequisitionLineWriter lineWriter,
    IDocumentSequence sequence,
    IDocumentEventRecorder events,
    RequisitionAccess access,
    RequisitionAssembler assembler,
    ITenantProvider tenants,
    IDateTimeProvider clock,
    IPurchaseBudgetControl budgetControl,
    IUnitOfWork unitOfWork)
    : IRequestHandler<SaveRequisitionCommand, RequisitionDto>
{
    /// <summary>
    /// The code of the refusal to edit a requisition that is no longer editable.
    /// </summary>
    public const string NotEditableCode = "requisition_not_editable";

    /// <inheritdoc/>
    public Task<RequisitionDto> Handle(SaveRequisitionCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<RequisitionDto> HandleCoreAsync(SaveRequisitionCommand command, CancellationToken cancellationToken)
    {
        PurchaseRequisition requisition;
        if (command.Id is { } id)
        {
            requisition = await requisitions.GetByIdAsync(id, cancellationToken).ConfigureAwait(false)
                ?? throw EntityNotFoundException.For(nameof(PurchaseRequisition), id);
            await access.EnsureCanChangeAsync(requisition, command.Legacy, cancellationToken).ConfigureAwait(false);
            if (!RequisitionStatuses.IsEditable(requisition.Status, command.Legacy) || requisition.IsLocked)
            {
                throw new BusinessRuleViolationException(NotEditableCode, $"A requisition in status {requisition.Status} cannot be edited.");
            }

            Apply(requisition, command);
            requisitions.Update(requisition);
        }
        else
        {
            var today = DateOnly.FromDateTime(clock.UtcNow);
            var number = await sequence.NextAsync(DocumentTypes.PurchaseRequisition, today.Year, cancellationToken).ConfigureAwait(false);
            requisition = new PurchaseRequisition(number.Number, access.RequireUserId());
            requisition.AssignTenant(tenants.TenantId);
            Apply(requisition, command);
            await requisitions.AddAsync(requisition, cancellationToken).ConfigureAwait(false);
            await events.RecordAsync(DocumentTypes.PurchaseRequisition, requisition.Id, "created", payload: null, cancellationToken).ConfigureAwait(false);
        }

        if (command.Lines.Value is { } lines)
        {
            requisition.SetTotal(await lineWriter.ReplaceAsync(requisition, lines, command.Legacy, cancellationToken).ConfigureAwait(false));
        }

        if (command.Id is null)
        {
            await budgetControl.CheckAsync(requisition, BudgetSpendStages.Create, cancellationToken).ConfigureAwait(false);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await assembler.AssembleAsync(requisition, withSteps: false, cancellationToken).ConfigureAwait(false);
    }

    private void Apply(PurchaseRequisition requisition, SaveRequisitionCommand command)
    {
        var fallbackDelivery = DateOnly.FromDateTime(clock.UtcNow).AddDays(14);
        requisition.Revise(new RequisitionHeader(
            command.Title.HasValue ? command.Title.Value : requisition.Title,
            command.DepartmentId.HasValue ? command.DepartmentId.Value : requisition.DepartmentId,
            command.CostCenterId.HasValue ? command.CostCenterId.Value : requisition.CostCenterId,
            command.ProjectId.HasValue ? command.ProjectId.Value : requisition.ProjectId,
            command.Urgency.Value ?? requisition.Urgency,
            command.RequestedDeliveryDate.HasValue ? command.RequestedDeliveryDate.Value ?? requisition.RequestedDeliveryDate : requisition.RequestedDeliveryDate ?? fallbackDelivery,
            command.EconomicJustification.HasValue ? command.EconomicJustification.Value : requisition.EconomicJustification,
            command.Currency.Value ?? requisition.Currency,
            command.Notes.HasValue ? command.Notes.Value : requisition.Notes));
    }
}
