// <copyright file="ChangeBillingStatusCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ProjectManagement.Common;
using FatturaFacile.Application.ProjectManagement.Projects;
using FatturaFacile.Domain.ProjectManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProjectManagement.Billing;

/// <summary>
/// Handles <see cref="ChangeBillingStatusCommand"/>. A closed contract is final; a contract billed by progress cannot be
/// activated without a value.
/// </summary>
/// <param name="projects">The projects.</param>
/// <param name="access">The management rights.</param>
/// <param name="book">The billing contracts.</param>
/// <param name="contracts">The contract store.</param>
/// <param name="journal">The audit trail.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ChangeBillingStatusCommandHandler(
    ProjectBook projects,
    PrjAccess access,
    BillingBook book,
    IRepository<PrjBillingContract> contracts,
    PrjJournal journal,
    IUnitOfWork unitOfWork) : IRequestHandler<ChangeBillingStatusCommand, BillingContractDto>
{
    /// <inheritdoc/>
    public Task<BillingContractDto> Handle(ChangeBillingStatusCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<BillingContractDto> HandleCoreAsync(ChangeBillingStatusCommand request, CancellationToken cancellationToken)
    {
        var project = await projects.RequireAsync(request.ProjectId, cancellationToken).ConfigureAwait(false);
        await access.EnsureCanManageAsync(project, cancellationToken).ConfigureAwait(false);
        var contract = await book.RequireAsync(project.Id, cancellationToken).ConfigureAwait(false);
        var target = request.BillingStatus.Value!;
        if (request.ExpectedVersion.Value is { } expected && expected != contract.Version)
        {
            throw BillingErrors.VersionConflict();
        }

        if (!PrjBillingVocabulary.NextStatuses(contract.BillingStatus).Contains(target, StringComparer.Ordinal))
        {
            throw BillingErrors.InvalidTransition(contract.BillingStatus, target);
        }

        if (string.Equals(target, PrjBillingVocabulary.ContractActive, StringComparison.Ordinal) && contract.ContractTotalValue <= 0m && PrjBillingVocabulary.BillsProgress(contract.BillingModel))
        {
            throw BillingErrors.ValueRequiredToActivate();
        }

        var from = contract.BillingStatus;
        contract.BillingStatus = target;
        contract.Version++;
        contracts.Update(contract);
        await journal.RecordAsync(
            project,
            "billing_contract_status",
            $"Billing contract {from} -> {target}",
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["billing_status"] = from },
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["billing_status"] = target },
            cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return BillingContractDto.From(contract);
    }
}
