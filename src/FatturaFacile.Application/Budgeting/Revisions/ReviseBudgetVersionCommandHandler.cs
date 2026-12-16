// <copyright file="ReviseBudgetVersionCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Budgeting.Common;
using FatturaFacile.Application.Budgeting.Versions;
using FatturaFacile.Domain.Budgeting;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Budgeting.Revisions;

/// <summary>Handles <see cref="ReviseBudgetVersionCommand"/>.</summary>
/// <param name="versions">The versions.</param>
/// <param name="copier">The copier.</param>
/// <param name="audit">The audit trail.</param>
/// <param name="presenter">The presenter.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ReviseBudgetVersionCommandHandler(
    IRepository<BudgetVersion> versions,
    BudgetVersionCopier copier,
    BudgetAuditTrail audit,
    BudgetVersionPresenter presenter,
    IUnitOfWork unitOfWork) : IRequestHandler<ReviseBudgetVersionCommand, BudgetVersionDto>
{
    private const int NameMaxLength = 160;

    /// <inheritdoc/>
    public Task<BudgetVersionDto> Handle(ReviseBudgetVersionCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<BudgetVersionDto> HandleCoreAsync(ReviseBudgetVersionCommand request, CancellationToken cancellationToken)
    {
        var baseline = await versions.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw BudgetErrors.VersionNotFound();
        if (!BudgetVersionRules.IsFormal(baseline.VersionType) || !BudgetVersionRules.IsApproved(baseline))
        {
            throw BudgetErrors.RevisionBaselineNotApproved();
        }

        var year = baseline.FiscalYear;
        var revisions = await versions.ListAsync(v => v.FiscalYear == year && v.VersionType == BudgetVersionTypes.Revised, cancellationToken).ConfigureAwait(false);
        if (revisions.Any(v => string.Equals(v.Status, BudgetVersionStatuses.Draft, StringComparison.Ordinal) || string.Equals(v.Status, BudgetVersionStatuses.Submitted, StringComparison.Ordinal)))
        {
            throw BudgetErrors.RevisionAlreadyOpen();
        }

        var number = 1 + revisions.Select(v => v.RevisionNumber).DefaultIfEmpty().Max();
        var suffix = request.NameSuffix.Replace(":number", number.ToString(CultureInfo.InvariantCulture), StringComparison.Ordinal);
        var name = request.Name.Value ?? $"{baseline.Name} - {suffix}";
        var revised = BudgetVersionCopier.DraftOf(baseline, name[..Math.Min(name.Length, NameMaxLength)], request.Description.Value, BudgetVersionTypes.Revised);
        revised.RevisionNumber = number;
        revised.RevisionReason = request.Reason.Value;
        await copier.CopyAsync(baseline, revised, 1m, cancellationToken).ConfigureAwait(false);

        var details = new BudgetAuditDetails
        {
            FromStatus = baseline.Status,
            ToStatus = revised.Status,
            Comment = request.Reason.Value,
            Payload = new Dictionary<string, object?>(StringComparer.Ordinal) { ["baseline_id"] = baseline.Id, ["revision_number"] = number },
        };
        await audit.RecordAsync(revised.Id, "revise", details, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await presenter.OneAsync(revised, withApprovals: false, cancellationToken).ConfigureAwait(false);
    }
}
