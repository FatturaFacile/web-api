// <copyright file="CreateGovFindingCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Governance;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.Governance;

/// <summary>Handles <see cref="CreateGovFindingCommand"/>.</summary>
/// <param name="access">The access rules.</param>
/// <param name="rules">The finding rules.</param>
/// <param name="findings">The findings.</param>
/// <param name="audits">The audits.</param>
/// <param name="ledger">The audit ledger.</param>
/// <param name="sequence">The progressive codes.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreateGovFindingCommandHandler(GovernanceAccess access, GovernanceFindings rules, IRepository<GovFinding> findings, IRepository<GovAudit> audits, GovernanceLedger ledger, IDocumentSequence sequence, GovernanceClock clock, IUnitOfWork unitOfWork) : IRequestHandler<CreateGovFindingCommand, GovFindingDto>
{
    /// <inheritdoc/>
    public Task<GovFindingDto> Handle(CreateGovFindingCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GovFindingDto> HandleCoreAsync(CreateGovFindingCommand request, CancellationToken cancellationToken)
    {
        await access.EnsureManagerAsync(cancellationToken).ConfigureAwait(false);
        var input = request.Input;
        if (input.AuditId is { } auditId)
        {
            var audit = await audits.GetByIdAsync(auditId, cancellationToken).ConfigureAwait(false);
            if (audit is not { IsDeleted: false })
            {
                throw GovernanceErrors.UnknownAudit();
            }

            if (!GovAuditStatuses.Fieldwork.Contains(audit.Status, StringComparer.Ordinal))
            {
                throw GovernanceErrors.FindingAuditNotInFieldwork(audit.Status);
            }
        }

        await rules.EnsureLinksAsync(input, cancellationToken).ConfigureAwait(false);
        var number = await sequence.NextAsync(DocumentTypes.GovernanceFinding, clock.Today.Year, cancellationToken).ConfigureAwait(false);
        var finding = new GovFinding
        {
            Code = number.Number,
            AuditId = input.AuditId,
            ControlId = input.ControlId,
            RiskId = input.RiskId,
            Source = input.Source!,
            Title = input.Title!,
            Description = input.Description,
            Severity = input.Severity!,
            Recommendation = input.Recommendation,
            OwnerId = input.OwnerId,
        };
        await findings.AddAsync(finding, cancellationToken).ConfigureAwait(false);
        await ledger.RecordAsync(
            "GOV_FINDING_RAISED",
            nameof(GovFinding),
            finding.Id,
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["severity"] = finding.Severity, ["source"] = finding.Source },
            cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await rules.PresentAsync(finding, cancellationToken).ConfigureAwait(false);
    }
}
