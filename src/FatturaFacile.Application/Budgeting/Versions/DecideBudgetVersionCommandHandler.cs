// <copyright file="DecideBudgetVersionCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Budgeting.Common;
using FatturaFacile.Domain.Budgeting;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Budgeting.Versions;

/// <summary>Handles <see cref="DecideBudgetVersionCommand"/>.</summary>
/// <param name="access">The approval permission.</param>
/// <param name="versions">The versions.</param>
/// <param name="lines">The lines.</param>
/// <param name="approvals">The approval trail.</param>
/// <param name="actor">The current user.</param>
/// <param name="clock">The clock.</param>
/// <param name="presenter">The presenter.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DecideBudgetVersionCommandHandler(BudgetApproverAccess access, IRepository<BudgetVersion> versions, IRepository<BudgetLine> lines, IRepository<BudgetApproval> approvals, ICurrentUserService actor, IDateTimeProvider clock, BudgetVersionPresenter presenter, IUnitOfWork unitOfWork)
    : IRequestHandler<DecideBudgetVersionCommand, BudgetVersionDto>
{
    /// <inheritdoc/>
    public Task<BudgetVersionDto> Handle(DecideBudgetVersionCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static void Require(BudgetVersion version, string action, params ReadOnlySpan<string> from)
    {
        if (!from.Contains(version.Status))
        {
            throw BudgetErrors.InvalidTransition(version.Status, action);
        }
    }

    private static Task Reject(BudgetVersion version, string? comment)
    {
        if (string.IsNullOrWhiteSpace(comment))
        {
            throw BudgetErrors.ReasonRequired();
        }

        Require(version, BudgetApprovalActions.Reject, BudgetVersionStatuses.Submitted, BudgetVersionStatuses.Approved);
        if (string.Equals(version.Status, BudgetVersionStatuses.Approved, StringComparison.Ordinal) && BudgetVersionRules.IsFormal(version.VersionType))
        {
            throw BudgetErrors.FormalImmutable();
        }

        version.Status = BudgetVersionStatuses.Draft;
        version.SubmittedBy = null;
        version.SubmittedAt = null;
        version.ApprovedBy = null;
        version.ApprovedAt = null;
        return Task.CompletedTask;
    }

    private async Task<BudgetVersionDto> HandleCoreAsync(DecideBudgetVersionCommand request, CancellationToken cancellationToken)
    {
        var version = await versions.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw BudgetErrors.VersionNotFound();
        if (!string.Equals(request.Action, BudgetApprovalActions.Submit, StringComparison.Ordinal))
        {
            await access.EnsureCanApproveAsync(cancellationToken).ConfigureAwait(false);
        }

        var previous = version.Status;
        await ApplyAsync(version, request, cancellationToken).ConfigureAwait(false);
        versions.Update(version);
        await approvals.AddAsync(
            new BudgetApproval { VersionId = version.Id, Action = request.Action, FromStatus = previous, ToStatus = version.Status, UserId = actor.UserId, Comment = request.Comment.Value },
            cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await presenter.OneAsync(version, withApprovals: true, cancellationToken).ConfigureAwait(false);
    }

    private Task ApplyAsync(BudgetVersion version, DecideBudgetVersionCommand request, CancellationToken cancellationToken) => request.Action switch
    {
        BudgetApprovalActions.Submit => SubmitAsync(version, cancellationToken),
        BudgetApprovalActions.Approve => ApproveAsync(version, cancellationToken),
        BudgetApprovalActions.Reject => Reject(version, request.Comment.Value),
        _ => Lock(version),
    };

    private async Task SubmitAsync(BudgetVersion version, CancellationToken cancellationToken)
    {
        Require(version, BudgetApprovalActions.Submit, BudgetVersionStatuses.Draft);
        var versionId = version.Id;
        if (!await lines.AnyAsync(l => l.VersionId == versionId, cancellationToken).ConfigureAwait(false))
        {
            throw BudgetErrors.ApprovalEmpty();
        }

        version.Status = BudgetVersionStatuses.Submitted;
        version.SubmittedBy = actor.UserId;
        version.SubmittedAt = clock.UtcNow;
    }

    private async Task ApproveAsync(BudgetVersion version, CancellationToken cancellationToken)
    {
        Require(version, BudgetApprovalActions.Approve, BudgetVersionStatuses.Submitted);
        if (string.Equals(version.VersionType, BudgetVersionTypes.Budget, StringComparison.Ordinal))
        {
            var (id, year) = (version.Id, version.FiscalYear);
            var others = await versions.ListAsync(v => v.Id != id && v.ApprovedBudgetYear == year, cancellationToken).ConfigureAwait(false);
            if (others.Count > 0)
            {
                throw BudgetErrors.BudgetExists(others[0].Name, year);
            }

            version.ApprovedBudgetYear = year;
        }
        else if (string.Equals(version.VersionType, BudgetVersionTypes.Revised, StringComparison.Ordinal))
        {
            await EnsureBaselineApprovedAsync(version, cancellationToken).ConfigureAwait(false);
        }

        version.Status = BudgetVersionStatuses.Approved;
        version.ApprovedBy = actor.UserId;
        version.ApprovedAt = clock.UtcNow;
    }

    private async Task EnsureBaselineApprovedAsync(BudgetVersion version, CancellationToken cancellationToken)
    {
        var baseline = version.BaseVersionId is { } baseId ? await versions.GetByIdAsync(baseId, cancellationToken).ConfigureAwait(false) : null;
        if (baseline?.Status is not (BudgetVersionStatuses.Approved or BudgetVersionStatuses.Locked))
        {
            throw BudgetErrors.BaselineNotApproved();
        }
    }

    private Task Lock(BudgetVersion version)
    {
        Require(version, BudgetApprovalActions.Lock, BudgetVersionStatuses.Approved);
        version.Status = BudgetVersionStatuses.Locked;
        version.LockedBy = actor.UserId;
        version.LockedAt = clock.UtcNow;
        return Task.CompletedTask;
    }
}
