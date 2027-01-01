// <copyright file="DeleteCrmLossReasonCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Crm.Pipelines;

/// <summary>Handles <see cref="DeleteCrmLossReasonCommand"/>.</summary>
/// <param name="reasons">The reasons.</param>
/// <param name="opportunities">The opportunities.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteCrmLossReasonCommandHandler(
    IRepository<CrmLossReason> reasons,
    IRepository<CrmOpportunity> opportunities,
    IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteCrmLossReasonCommand, Unit>
{
    /// <inheritdoc/>
    public Task<Unit> Handle(DeleteCrmLossReasonCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<Unit> HandleCoreAsync(DeleteCrmLossReasonCommand request, CancellationToken cancellationToken)
    {
        var reason = await reasons.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(CrmLossReason), request.Id);
        if (await opportunities.AnyAsync(o => o.LossReasonCode == reason.Code, cancellationToken).ConfigureAwait(false))
        {
            throw new FieldRuleViolationException("crm_loss_reason_in_use", "loss_reason", "The loss reason is used by lost opportunities and cannot be deleted.");
        }

        reasons.Remove(reason);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return Unit.Value;
    }
}
