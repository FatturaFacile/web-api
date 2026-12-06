// <copyright file="DeleteRequisitionCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Buying;
using FatturaFacile.Domain.Buying.Requisitions;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Buying.Requisitions;

/// <summary>
/// Handles <see cref="DeleteRequisitionCommand"/>: only a draft can be deleted.
/// </summary>
/// <param name="requisitions">The requisition repository.</param>
/// <param name="lineWriter">The line writer.</param>
/// <param name="lines">The line repository.</param>
/// <param name="access">The authorization rules.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteRequisitionCommandHandler(
    IRepository<PurchaseRequisition> requisitions,
    RequisitionLineWriter lineWriter,
    IRepository<PurchaseRequisitionLine> lines,
    RequisitionAccess access,
    IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteRequisitionCommand, bool>
{
    /// <summary>
    /// The code of the refusal to delete a requisition that is not a draft.
    /// </summary>
    public const string NotDraftCode = "requisition_not_deletable";

    /// <inheritdoc/>
    public Task<bool> Handle(DeleteRequisitionCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<bool> HandleCoreAsync(DeleteRequisitionCommand command, CancellationToken cancellationToken)
    {
        var requisition = await requisitions.GetByIdAsync(command.Id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(PurchaseRequisition), command.Id);
        await access.EnsureCanChangeAsync(requisition, command.Legacy, cancellationToken).ConfigureAwait(false);
        if (!StatusMatch.Is(requisition.Status, RequisitionStatuses.Draft) || (command.Legacy && requisition.IsLocked))
        {
            throw new BusinessRuleViolationException(NotDraftCode, "Only a draft requisition can be deleted.");
        }

        foreach (var line in await lineWriter.ListAsync(requisition.Id, cancellationToken).ConfigureAwait(false))
        {
            lines.Remove(line);
        }

        requisitions.Remove(requisition);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return true;
    }
}
