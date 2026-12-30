// <copyright file="GovernanceFindings.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Governance;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Governance;

/// <summary>The lookups, links, remediation alignment and presentation of findings.</summary>
/// <param name="findings">The findings.</param>
/// <param name="actions">The actions.</param>
/// <param name="controls">The controls.</param>
/// <param name="risks">The risks.</param>
/// <param name="directory">The member names.</param>
/// <param name="ledger">The audit ledger.</param>
/// <param name="mapper">The mapper.</param>
public sealed class GovernanceFindings(
    IRepository<GovFinding> findings,
    IRepository<GovAction> actions,
    IRepository<GovControl> controls,
    IRepository<GovRisk> risks,
    GovernanceDirectory directory,
    GovernanceLedger ledger,
    IMapper mapper)
{
    /// <summary>Gets a finding of the company or refuses with 404.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The finding.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">The finding does not exist.</exception>
    public async Task<GovFinding> RequireAsync(Guid id, CancellationToken cancellationToken)
    {
        var finding = await findings.GetByIdAsync(id, cancellationToken).ConfigureAwait(false);
        return finding is { IsDeleted: false } ? finding : throw GovernanceErrors.FindingNotFound();
    }

    /// <summary>Refuses a control, a risk or an owner that the company does not have.</summary>
    /// <param name="input">The fields.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    /// <exception cref="Domain.Exceptions.FieldRuleViolationException">A link does not exist.</exception>
    public Task EnsureLinksAsync(GovFindingInput input, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(input);
        return EnsureLinksCoreAsync(input, cancellationToken);
    }

    /// <summary>
    /// Aligns a finding with its actions after one of them changed: a live action puts it in remediation, the
    /// verification of all of them resolves it. The finding is always written, so that concurrent changes conflict.
    /// </summary>
    /// <param name="finding">The tracked finding.</param>
    /// <param name="changed">The action just added or changed, not yet saved.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task RefreshRemediationAsync(GovFinding finding, GovAction changed, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(finding);
        ArgumentNullException.ThrowIfNull(changed);
        return RefreshCoreAsync(finding, changed, cancellationToken);
    }

    /// <summary>Presents findings with their people and number of actions.</summary>
    /// <param name="rows">The findings.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The views.</returns>
    public Task<IReadOnlyList<GovFindingDto>> PresentAsync(IReadOnlyList<GovFinding> rows, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(rows);
        return PresentManyAsync(rows, cancellationToken);
    }

    /// <summary>Presents one finding.</summary>
    /// <param name="finding">The finding.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The view.</returns>
    public Task<GovFindingDto> PresentAsync(GovFinding finding, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(finding);
        return PresentOneAsync(finding, cancellationToken);
    }

    private async Task EnsureLinksCoreAsync(GovFindingInput input, CancellationToken cancellationToken)
    {
        if (input.ControlId is { } controlId && !await controls.AnyAsync(c => c.Id == controlId, cancellationToken).ConfigureAwait(false))
        {
            throw GovernanceErrors.UnknownFindingControl();
        }

        if (input.RiskId is { } riskId && !await risks.AnyAsync(r => r.Id == riskId, cancellationToken).ConfigureAwait(false))
        {
            throw GovernanceErrors.UnknownRisk();
        }

        await directory.EnsureOwnerAsync(input.OwnerId, cancellationToken).ConfigureAwait(false);
    }

    private async Task RefreshCoreAsync(GovFinding finding, GovAction changed, CancellationToken cancellationToken)
    {
        var stored = await actions.ListAsync(a => a.FindingId == finding.Id && a.Id != changed.Id, cancellationToken).ConfigureAwait(false);
        List<GovAction> live = [.. stored.Append(changed).Where(a => !string.Equals(a.Status, GovActionStatuses.Cancelled, StringComparison.Ordinal))];
        var target = finding.Status switch
        {
            GovFindingStatuses.Closed or GovFindingStatuses.RiskAccepted => null,
            GovFindingStatuses.Remediation when live.Count == 0 => GovFindingStatuses.Open,
            _ when live.Count == 0 => null,
            _ when live.TrueForAll(a => string.Equals(a.Status, GovActionStatuses.Verified, StringComparison.Ordinal)) => GovFindingStatuses.Resolved,
            _ => GovFindingStatuses.Remediation,
        };
        var from = finding.Status;
        findings.Update(finding);
        if (target is null || string.Equals(target, from, StringComparison.Ordinal))
        {
            return;
        }

        finding.Status = target;
        await ledger.RecordAsync(
            "GOV_FINDING_TRANSITIONED",
            nameof(GovFinding),
            finding.Id,
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["from"] = from, ["to"] = target, ["automatic"] = true },
            cancellationToken).ConfigureAwait(false);
    }

    private async Task<GovFindingDto> PresentOneAsync(GovFinding finding, CancellationToken cancellationToken) =>
        (await PresentAsync([finding], cancellationToken).ConfigureAwait(false))[0];

    private async Task<IReadOnlyList<GovFindingDto>> PresentManyAsync(IReadOnlyList<GovFinding> rows, CancellationToken cancellationToken)
    {
        var people = await directory.ReferencesAsync(rows.SelectMany(f => new[] { f.OwnerId, f.AcceptedBy, f.ClosedBy }), cancellationToken).ConfigureAwait(false);
        List<Guid> ids = [.. rows.Select(f => f.Id)];
        var linked = await actions.ListAsync(a => ids.Contains(a.FindingId), cancellationToken).ConfigureAwait(false);
        var counts = linked.GroupBy(a => a.FindingId).ToDictionary(g => g.Key, g => g.Count());
        return
        [
            .. rows.Select(f => mapper.Map<GovFindingDto>(f) with
            {
                Owner = f.OwnerId is { } owner ? people[owner] : null,
                AcceptedBy = f.AcceptedBy is { } accepter ? people[accepter] : null,
                ClosedBy = f.ClosedBy is { } closer ? people[closer] : null,
                ActionsCount = counts.GetValueOrDefault(f.Id),
            }),
        ];
    }
}
