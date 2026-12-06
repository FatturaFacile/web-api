// <copyright file="CancelRequisitionCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Buying;
using FatturaFacile.Domain.Buying.Requisitions;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Buying.Requisitions;

/// <summary>
/// Handles <see cref="CancelRequisitionCommand"/>: a converted or cancelled requisition cannot be cancelled.
/// </summary>
/// <param name="requisitions">The requisition repository.</param>
/// <param name="assembler">The DTO assembler.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CancelRequisitionCommandHandler(
    IRepository<PurchaseRequisition> requisitions,
    RequisitionAssembler assembler,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork)
    : IRequestHandler<CancelRequisitionCommand, RequisitionDto>
{
    /// <summary>
    /// The code of the refusal to cancel a requisition in a final status.
    /// </summary>
    public const string NotCancellableCode = "requisition_not_cancellable";

    /// <inheritdoc/>
    public Task<RequisitionDto> Handle(CancelRequisitionCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<RequisitionDto> HandleCoreAsync(CancelRequisitionCommand command, CancellationToken cancellationToken)
    {
        var requisition = await requisitions.GetByIdAsync(command.Id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(PurchaseRequisition), command.Id);
        if (StatusMatch.In(requisition.Status, RequisitionStatuses.Converted, RequisitionStatuses.Ordered, RequisitionStatuses.Cancelled))
        {
            throw new BusinessRuleViolationException(NotCancellableCode, $"A requisition in status {requisition.Status} cannot be cancelled.");
        }

        requisition.Cancel(clock.UtcNow);
        requisitions.Update(requisition);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await assembler.AssembleAsync(requisition, withSteps: false, cancellationToken).ConfigureAwait(false);
    }
}
