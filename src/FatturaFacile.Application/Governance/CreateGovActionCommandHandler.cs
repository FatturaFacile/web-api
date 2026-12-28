// <copyright file="CreateGovActionCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Governance;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.Governance;

/// <summary>Handles <see cref="CreateGovActionCommand"/>.</summary>
/// <param name="access">The access rules.</param>
/// <param name="findingRules">The finding rules.</param>
/// <param name="rules">The action rules.</param>
/// <param name="actions">The actions.</param>
/// <param name="directory">The members.</param>
/// <param name="ledger">The audit ledger.</param>
/// <param name="sequence">The progressive codes.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreateGovActionCommandHandler(GovernanceAccess access, GovernanceFindings findingRules, GovernanceActions rules, IRepository<GovAction> actions, GovernanceDirectory directory, GovernanceLedger ledger, IDocumentSequence sequence, GovernanceClock clock, IUnitOfWork unitOfWork) : IRequestHandler<CreateGovActionCommand, GovActionDto>
{
    /// <inheritdoc/>
    public Task<GovActionDto> Handle(CreateGovActionCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GovActionDto> HandleCoreAsync(CreateGovActionCommand request, CancellationToken cancellationToken)
    {
        var finding = await findingRules.RequireAsync(request.FindingId, cancellationToken).ConfigureAwait(false);
        await access.EnsureManagerAsync(cancellationToken).ConfigureAwait(false);
        if (!GovFindingStatuses.StillOpen.Contains(finding.Status, StringComparer.Ordinal))
        {
            throw GovernanceErrors.ActionFindingClosed(finding.Status);
        }

        var input = request.Input;
        await directory.EnsureOwnerAsync(input.OwnerId, cancellationToken).ConfigureAwait(false);
        rules.EnsureTerm(finding.Severity, input.DueDate!.Value);
        var number = await sequence.NextAsync(DocumentTypes.GovernanceAction, clock.Today.Year, cancellationToken).ConfigureAwait(false);
        var action = new GovAction
        {
            FindingId = finding.Id,
            Code = number.Number,
            Title = input.Title!,
            Description = input.Description,
            OwnerId = input.OwnerId!.Value,
            DueDate = input.DueDate.Value,
        };
        await actions.AddAsync(action, cancellationToken).ConfigureAwait(false);
        await findingRules.RefreshRemediationAsync(finding, action, cancellationToken).ConfigureAwait(false);
        await ledger.RecordAsync(
            "GOV_ACTION_RAISED",
            nameof(GovAction),
            action.Id,
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["finding_id"] = finding.Id, ["due_date"] = action.DueDate },
            cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await rules.PresentAsync(action, cancellationToken).ConfigureAwait(false);
    }
}
