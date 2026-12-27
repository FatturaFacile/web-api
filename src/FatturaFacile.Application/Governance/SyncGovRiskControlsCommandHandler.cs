// <copyright file="SyncGovRiskControlsCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Governance;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Governance;

/// <summary>Handles <see cref="SyncGovRiskControlsCommand"/>.</summary>
/// <param name="access">The policy.</param>
/// <param name="rules">The risk rules.</param>
/// <param name="links">The links.</param>
/// <param name="controls">The controls.</param>
/// <param name="ledger">The ledger events.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SyncGovRiskControlsCommandHandler(GovernanceAccess access, GovernanceRisks rules, IRepository<GovRiskControl> links, IRepository<GovControl> controls, GovernanceLedger ledger, IUnitOfWork unitOfWork) : IRequestHandler<SyncGovRiskControlsCommand, GovRiskDto>
{
    /// <inheritdoc/>
    public Task<GovRiskDto> Handle(SyncGovRiskControlsCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GovRiskDto> HandleCoreAsync(SyncGovRiskControlsCommand request, CancellationToken cancellationToken)
    {
        var risk = await rules.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        await access.EnsureManagerAsync(cancellationToken).ConfigureAwait(false);
        var wanted = request.Input.ControlIds!.ToHashSet();
        List<Guid> ids = [.. wanted];
        if (await controls.CountAsync(c => ids.Contains(c.Id), cancellationToken).ConfigureAwait(false) != ids.Count)
        {
            throw GovernanceErrors.UnknownControl();
        }

        var current = await links.ListAsync(l => l.RiskId == risk.Id, cancellationToken).ConfigureAwait(false);
        foreach (var link in current.Where(l => !wanted.Contains(l.ControlId)))
        {
            links.Remove(link);
        }

        foreach (var controlId in ids.Except(current.Select(l => l.ControlId)))
        {
            await links.AddAsync(new GovRiskControl { RiskId = risk.Id, ControlId = controlId }, cancellationToken).ConfigureAwait(false);
        }

        await ledger.RecordAsync(
            "GOV_RISK_CONTROLS_CHANGED",
            nameof(GovRisk),
            risk.Id,
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["controls"] = ids.Count },
            cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await rules.PresentAsync(risk, withControls: true, cancellationToken).ConfigureAwait(false);
    }
}
