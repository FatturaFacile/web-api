// <copyright file="GovernanceControls.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Governance;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Governance;

/// <summary>The shared rules of the controls library.</summary>
/// <param name="controls">The controls.</param>
/// <param name="links">The links to risks.</param>
/// <param name="directory">The members.</param>
/// <param name="ledger">The ledger events.</param>
/// <param name="clock">The clock.</param>
/// <param name="mapper">The mapper.</param>
public sealed class GovernanceControls(
    IRepository<GovControl> controls,
    IRepository<GovRiskControl> links,
    GovernanceDirectory directory,
    GovernanceLedger ledger,
    GovernanceClock clock,
    IMapper mapper)
{
    /// <summary>The type name on the ledger.</summary>
    public const string ResourceType = "GovControl";

    /// <summary>Gets a control of the company or refuses with 404.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The control.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">The control does not exist.</exception>
    public async Task<GovControl> RequireAsync(Guid id, CancellationToken cancellationToken)
    {
        var control = await controls.GetByIdAsync(id, cancellationToken).ConfigureAwait(false);
        return control is { IsDeleted: false } ? control : throw GovernanceErrors.ControlNotFound();
    }

    /// <summary>Gets the date of the next test, from the date of the last one or today.</summary>
    /// <param name="control">The control.</param>
    /// <param name="from">The date of the last test.</param>
    /// <returns>The date.</returns>
    public DateOnly NextTestDate(GovControl control, DateOnly? from)
    {
        ArgumentNullException.ThrowIfNull(control);
        return (from ?? clock.Today).AddMonths(GovControlFrequencies.TestIntervalMonths(control.Frequency));
    }

    /// <summary>Moves a control to another status; activating schedules the first test.</summary>
    /// <param name="control">The control.</param>
    /// <param name="to">The requested status.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task ChangeStatusAsync(GovControl control, string to, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(control);
        var from = control.Status;
        GovernanceStatusMachine.EnsureAllowed(GovControlStatuses.Transitions, from, to);
        control.Status = to;
        if (string.Equals(to, GovControlStatuses.Active, StringComparison.Ordinal))
        {
            control.NextTestDueDate ??= NextTestDate(control, control.LastTestedAt);
        }

        return ledger.RecordAsync(
            "GOV_CONTROL_STATUS_CHANGED",
            ResourceType,
            control.Id,
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["from"] = from, ["to"] = to },
            cancellationToken);
    }

    /// <summary>Presents controls with their owners.</summary>
    /// <param name="rows">The controls.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The views.</returns>
    public Task<IReadOnlyList<GovControlDto>> PresentAsync(IReadOnlyList<GovControl> rows, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(rows);
        return PresentManyAsync(rows, cancellationToken);
    }

    /// <summary>Presents one control.</summary>
    /// <param name="control">The control.</param>
    /// <param name="withRisks">Whether to add the ids of the mitigated risks.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The view.</returns>
    public Task<GovControlDto> PresentAsync(GovControl control, bool withRisks, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(control);
        return PresentOneAsync(control, withRisks, cancellationToken);
    }

    private async Task<IReadOnlyList<GovControlDto>> PresentManyAsync(IReadOnlyList<GovControl> rows, CancellationToken cancellationToken)
    {
        var owners = await directory.ReferencesAsync(rows.Select(r => r.OwnerId), cancellationToken).ConfigureAwait(false);
        var today = clock.Today;
        return
        [
            .. rows.Select(c => mapper.Map<GovControlDto>(c) with
            {
                Owner = c.OwnerId is { } owner ? owners[owner] : null,
                IsTestOverdue = string.Equals(c.Status, GovControlStatuses.Active, StringComparison.Ordinal) && c.NextTestDueDate < today,
            }),
        ];
    }

    private async Task<GovControlDto> PresentOneAsync(GovControl control, bool withRisks, CancellationToken cancellationToken)
    {
        var view = (await PresentAsync([control], cancellationToken).ConfigureAwait(false))[0];
        if (!withRisks)
        {
            return view;
        }

        var linked = await links.ListAsync(l => l.ControlId == control.Id, cancellationToken).ConfigureAwait(false);
        return view with { RiskIds = [.. linked.Select(l => l.RiskId)] };
    }
}
