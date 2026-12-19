// <copyright file="DecideApprovalCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.DocumentManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>Handles <see cref="DecideApprovalCommand"/>.</summary>
/// <param name="requests">The approval requests.</param>
/// <param name="finder">The approval finder.</param>
/// <param name="steps">The steps of the templates.</param>
/// <param name="decisions">The decisions.</param>
/// <param name="access">The access rules.</param>
/// <param name="presenter">The presenter.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DecideApprovalCommandHandler(
    IRepository<DmsApprovalRequest> requests,
    DmsApprovalFinder finder,
    IRepository<DmsApprovalTemplateStep> steps,
    IRepository<DmsApprovalDecision> decisions,
    DmsAccess access,
    DmsApprovalPresenter presenter,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork)
    : IRequestHandler<DecideApprovalCommand, DmsApprovalRequestDto>
{
    /// <inheritdoc/>
    public Task<DmsApprovalRequestDto> Handle(DecideApprovalCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<DmsApprovalRequestDto> HandleCoreAsync(DecideApprovalCommand command, CancellationToken cancellationToken)
    {
        var viewer = await access.ViewerAsync(cancellationToken).ConfigureAwait(false);
        var approval = await finder.RequireVisibleAsync(command.Id, viewer, cancellationToken).ConfigureAwait(false);

        if (!string.Equals(approval.Status, DmsApprovalStatuses.Pending, StringComparison.Ordinal))
        {
            throw DmsErrors.NotPending();
        }

        var templateId = approval.TemplateId;
        var stepRows = templateId is null
            ? []
            : await steps.ListAsync(s => s.TemplateId == templateId, cancellationToken).ConfigureAwait(false);
        var step = DmsApprovalRules.CurrentStep(approval, stepRows);
        if (step is null || approval.RequestedBy == viewer.UserId || !DmsApprovalRules.IsApprover(step, viewer))
        {
            throw DmsErrors.NotApprover();
        }

        var now = clock.UtcNow;
        await decisions.AddAsync(
            new DmsApprovalDecision
            {
                RequestId = approval.Id,
                StepPosition = step.Position,
                StepName = step.Name,
                DecidedBy = viewer.UserId,
                Decision = command.Approve ? DmsDecisions.Approved : DmsDecisions.Rejected,
                Comment = command.Comment,
                DecidedAt = now,
            },
            cancellationToken).ConfigureAwait(false);
        if (!command.Approve)
        {
            approval.Status = DmsApprovalStatuses.Rejected;
            approval.CompletedAt = now;
        }
        else if (approval.CurrentStep >= approval.TotalSteps)
        {
            approval.Status = DmsApprovalStatuses.Approved;
            approval.CompletedAt = now;
        }
        else
        {
            approval.CurrentStep++;
        }

        requests.Update(approval);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return (await presenter.PresentAsync([approval], withDecisions: true, cancellationToken).ConfigureAwait(false))[0];
    }
}
