// <copyright file="DeleteGovRiskCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Governance;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Governance;

/// <summary>Handles <see cref="DeleteGovRiskCommand"/>.</summary>
/// <param name="access">The policy.</param>
/// <param name="rules">The risk rules.</param>
/// <param name="risks">The risks.</param>
/// <param name="links">The links.</param>
/// <param name="findings">The findings.</param>
/// <param name="ledger">The ledger events.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteGovRiskCommandHandler(GovernanceAccess access, GovernanceRisks rules, IRepository<GovRisk> risks, IRepository<GovRiskControl> links, IRepository<GovFinding> findings, GovernanceLedger ledger, IUnitOfWork unitOfWork) : IRequestHandler<DeleteGovRiskCommand, bool>
{
    /// <inheritdoc/>
    public Task<bool> Handle(DeleteGovRiskCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<bool> HandleCoreAsync(DeleteGovRiskCommand request, CancellationToken cancellationToken)
    {
        var risk = await rules.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        await access.EnsureManagerAsync(cancellationToken).ConfigureAwait(false);
        var open = GovFindingStatuses.StillOpen;
        if (await findings.AnyAsync(f => f.RiskId == risk.Id && open.Contains(f.Status), cancellationToken).ConfigureAwait(false))
        {
            throw GovernanceErrors.OpenFindings();
        }

        foreach (var link in await links.ListAsync(l => l.RiskId == risk.Id, cancellationToken).ConfigureAwait(false))
        {
            links.Remove(link);
        }

        risks.Remove(risk);
        await ledger.RecordAsync("GOV_RISK_DELETED", nameof(GovRisk), risk.Id, details: null, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return true;
    }
}
