// <copyright file="CloseCaseCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.CreditManagement.Collection;
using FatturaFacile.Application.CreditManagement.Common;
using FatturaFacile.Domain.CreditManagement;
using FatturaFacile.Domain.Receivables;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.CreditManagement.Cases;

/// <summary>
/// Handles <see cref="CloseCaseCommand"/> (Laravel "CollectionCaseService::close"): a write-off is decided by an approver; a case
/// is resolved only after its amounts were re-read and nothing is outstanding.
/// </summary>
/// <param name="cases">The cases.</param>
/// <param name="disputes">The disputes.</param>
/// <param name="engine">The case engine.</param>
/// <param name="access">The approval permission.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="presenter">The answer builder.</param>
public sealed class CloseCaseCommandHandler(
    IRepository<CreditCollectionCase> cases,
    IRepository<CreditDispute> disputes,
    CollectionCaseEngine engine,
    CreditApprovalAccess access,
    IUnitOfWork unitOfWork,
    CollectionCasePresenter presenter) : IRequestHandler<CloseCaseCommand, CollectionCaseDto>
{
    /// <inheritdoc/>
    public Task<CollectionCaseDto> Handle(CloseCaseCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CollectionCaseDto> HandleCoreAsync(CloseCaseCommand command, CancellationToken cancellationToken)
    {
        var found = await cases.GetByIdAsync(command.Id, cancellationToken).ConfigureAwait(false) ?? throw CreditManagementErrors.CaseNotFound();
        var outcome = command.Outcome.Value;
        if (string.Equals(outcome, CreditCaseStatuses.WrittenOff, StringComparison.Ordinal))
        {
            await access.EnsureApproverAsync(cancellationToken).ConfigureAwait(false);
        }

        CollectionCaseEngine.EnsureOpen(found);
        var caseId = found.Id;
        if (await disputes.AnyAsync(d => d.CaseId == caseId && (d.Status == CreditDisputeStatuses.Open || d.Status == CreditDisputeStatuses.UnderReview), cancellationToken).ConfigureAwait(false))
        {
            throw CreditManagementErrors.CaseOpenDisputes();
        }

        if (string.Equals(outcome, CreditCaseStatuses.Resolved, StringComparison.Ordinal))
        {
            _ = await engine.RefreshAsync(found, cancellationToken).ConfigureAwait(false);
            if (!string.Equals(found.Status, CreditCaseStatuses.Resolved, StringComparison.Ordinal))
            {
                throw CreditManagementErrors.CaseStillOutstanding(ReceivablesMath.Round(found.OutstandingAmount).ToString("0.00", System.Globalization.CultureInfo.InvariantCulture));
            }
        }
        else
        {
            await engine.CloseAsync(found, CreditCaseStatuses.WrittenOff, cancellationToken).ConfigureAwait(false);
        }

        if (command.Note.Value is { } note)
        {
            found.Notes = (found.Notes + "\n" + note).Trim();
            cases.Update(found);
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        }

        return await presenter.DetailAsync(found, cancellationToken).ConfigureAwait(false);
    }
}
