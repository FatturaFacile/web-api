// <copyright file="GovernanceRisks.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Governance;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Governance;

/// <summary>The shared rules of the risk register.</summary>
/// <param name="risks">The risks.</param>
/// <param name="controls">The controls.</param>
/// <param name="links">The links between them.</param>
/// <param name="controlRules">The presenter of controls.</param>
/// <param name="directory">The members.</param>
/// <param name="clock">The clock.</param>
/// <param name="mapper">The mapper.</param>
public sealed class GovernanceRisks(
    IRepository<GovRisk> risks,
    IRepository<GovControl> controls,
    IRepository<GovRiskControl> links,
    GovernanceControls controlRules,
    GovernanceDirectory directory,
    GovernanceClock clock,
    IMapper mapper)
{
    /// <summary>Sets the inherent and residual scores, checking that the residual does not exceed the inherent.</summary>
    /// <param name="risk">The risk, holding the merged likelihood and impact values.</param>
    /// <exception cref="Domain.Exceptions.FieldRuleViolationException">The residual score exceeds the inherent one.</exception>
    public static void Score(GovRisk risk)
    {
        ArgumentNullException.ThrowIfNull(risk);
        if (risk.ResidualLikelihood is { } likelihood && risk.ResidualImpact is { } impact)
        {
            if (likelihood > risk.Likelihood || impact > risk.Impact)
            {
                throw GovernanceErrors.ResidualExceedsInherent();
            }

            risk.ResidualScore = likelihood * impact;
        }
        else
        {
            (risk.ResidualLikelihood, risk.ResidualImpact, risk.ResidualScore) = (null, null, null);
        }

        risk.InherentScore = risk.Likelihood * risk.Impact;
    }

    /// <summary>Gets a risk of the company or refuses with 404.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The risk.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">The risk does not exist.</exception>
    public async Task<GovRisk> RequireAsync(Guid id, CancellationToken cancellationToken)
    {
        var risk = await risks.GetByIdAsync(id, cancellationToken).ConfigureAwait(false);
        return risk is { IsDeleted: false } ? risk : throw GovernanceErrors.RiskNotFound();
    }

    /// <summary>Gets the default date of the next review, by the current rating.</summary>
    /// <param name="risk">The scored risk.</param>
    /// <returns>The date.</returns>
    public DateOnly DefaultReviewDate(GovRisk risk)
    {
        ArgumentNullException.ThrowIfNull(risk);
        var months = GovRiskRating.Of(risk.ResidualScore ?? risk.InherentScore) switch
        {
            GovRiskRating.Critical => 3,
            GovRiskRating.High => 6,
            _ => 12,
        };
        return clock.Today.AddMonths(months);
    }

    /// <summary>Presents risks with their owners.</summary>
    /// <param name="rows">The risks.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The views.</returns>
    public Task<IReadOnlyList<GovRiskDto>> PresentAsync(IReadOnlyList<GovRisk> rows, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(rows);
        return PresentManyAsync(rows, cancellationToken);
    }

    /// <summary>Presents one risk with its owner.</summary>
    /// <param name="risk">The risk.</param>
    /// <param name="withControls">Whether to add the mitigating controls.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The view.</returns>
    public Task<GovRiskDto> PresentAsync(GovRisk risk, bool withControls, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(risk);
        return PresentOneAsync(risk, withControls, cancellationToken);
    }

    private async Task<IReadOnlyList<GovRiskDto>> PresentManyAsync(IReadOnlyList<GovRisk> rows, CancellationToken cancellationToken)
    {
        var owners = await directory.ReferencesAsync(rows.Select(r => r.OwnerId), cancellationToken).ConfigureAwait(false);
        var today = clock.Today;
        return
        [
            .. rows.Select(r => mapper.Map<GovRiskDto>(r) with
            {
                Owner = r.OwnerId is { } owner ? owners[owner] : null,
                IsReviewOverdue = GovRiskStatuses.Live.Contains(r.Status, StringComparer.Ordinal) && r.NextReviewDate < today,
            }),
        ];
    }

    private async Task<GovRiskDto> PresentOneAsync(GovRisk risk, bool withControls, CancellationToken cancellationToken)
    {
        var view = (await PresentAsync([risk], cancellationToken).ConfigureAwait(false))[0];
        if (!withControls)
        {
            return view;
        }

        var linked = await links.ListAsync(l => l.RiskId == risk.Id, cancellationToken).ConfigureAwait(false);
        List<Guid> ids = [.. linked.Select(l => l.ControlId)];
        var rows = await controls.ListAsync(c => ids.Contains(c.Id), cancellationToken).ConfigureAwait(false);
        var presented = await controlRules.PresentAsync([.. rows.OrderBy(c => c.Code, StringComparer.Ordinal)], cancellationToken).ConfigureAwait(false);
        return view with { Controls = presented };
    }
}
