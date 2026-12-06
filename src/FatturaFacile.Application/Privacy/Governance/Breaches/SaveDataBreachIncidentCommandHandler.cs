// <copyright file="SaveDataBreachIncidentCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Privacy;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Privacy.Governance.Breaches;

/// <summary>
/// Handles <see cref="SaveDataBreachIncidentCommand"/> (Laravel "BreachIncidentService::create" and "update"). A new incident
/// is numbered "BRE-{year}-{nnnn}" and gets its 72 hour deadline from the detection instant; an update that sets the
/// authority notification of an incident still being investigated moves it to "notified_authority".
/// </summary>
/// <param name="incidents">The incident repository.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class SaveDataBreachIncidentCommandHandler(IRepository<DataBreachIncident> incidents, IDateTimeProvider clock, IUnitOfWork unitOfWork, IMapper mapper)
    : IRequestHandler<SaveDataBreachIncidentCommand, DataBreachIncidentDto>
{
    /// <inheritdoc/>
    public Task<DataBreachIncidentDto> Handle(SaveDataBreachIncidentCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static void Apply(DataBreachIncident incident, SaveDataBreachIncidentCommand command)
    {
        if (command.Title.HasValue)
        {
            incident.Retitle(command.Title.Value!);
        }

        if (command.Description.HasValue)
        {
            incident.Describe(command.Description.Value);
        }

        if (command.DetectedAt.Value is { } detectedAt)
        {
            incident.ChangeDetectedAt(detectedAt);
        }

        if (command.Jurisdiction.HasValue)
        {
            incident.ChangeJurisdiction(command.Jurisdiction.Value!);
        }

        if (command.Severity.HasValue)
        {
            incident.ChangeSeverity(command.Severity.Value!);
        }

        if (command.RiskToRightsAndFreedoms.HasValue)
        {
            incident.ChangeRisk(command.RiskToRightsAndFreedoms.Value!);
        }

        if (command.AffectedSubjectsCount.HasValue)
        {
            incident.SetAffectedSubjectsCount(command.AffectedSubjectsCount.Value ?? 0);
        }

        if (command.AffectedDataCategories.HasValue)
        {
            incident.SetAffectedDataCategories(command.AffectedDataCategories.Value ?? []);
        }

        if (command.ContainmentMeasures.HasValue)
        {
            incident.SetContainmentMeasures(command.ContainmentMeasures.Value);
        }

        if (command.RemediationPlan.HasValue)
        {
            incident.SetRemediationPlan(command.RemediationPlan.Value);
        }

        if (command.AuthorityReferenceNumber.HasValue)
        {
            incident.SetAuthorityReferenceNumber(command.AuthorityReferenceNumber.Value);
        }

        if (command.SubjectsNotifiedAt.HasValue)
        {
            incident.SetSubjectsNotifiedAt(command.SubjectsNotifiedAt.Value);
        }

        ApplyAuthorityNotification(incident, command);
        if (command.Status.Value is { } status)
        {
            incident.ChangeStatus(status);
        }
    }

    private static void ApplyAuthorityNotification(DataBreachIncident incident, SaveDataBreachIncidentCommand command)
    {
        if (!command.AuthorityNotifiedAt.HasValue)
        {
            return;
        }

        incident.SetAuthorityNotifiedAt(command.AuthorityNotifiedAt.Value);
        if (command.AuthorityNotifiedAt.Value is not null
            && command.Status.Value is null
            && string.Equals(incident.Status, BreachStatuses.Investigating, StringComparison.Ordinal))
        {
            incident.ChangeStatus(BreachStatuses.NotifiedAuthority);
        }
    }

    private async Task<DataBreachIncidentDto> HandleCoreAsync(SaveDataBreachIncidentCommand command, CancellationToken cancellationToken)
    {
        DataBreachIncident incident;
        if (command.Id is { } id)
        {
            incident = await incidents.GetByIdAsync(id, cancellationToken).ConfigureAwait(false)
                ?? throw EntityNotFoundException.For(nameof(DataBreachIncident), id);
            Apply(incident, command);
        }
        else
        {
            var detected = command.DetectedAt.Value ?? clock.UtcNow;
            var prefix = $"BRE-{detected.Year.ToString(CultureInfo.InvariantCulture)}-";
            var count = await incidents.CountAsync(i => i.IncidentCode.StartsWith(prefix), cancellationToken).ConfigureAwait(false);
            incident = new DataBreachIncident(
                prefix + (count + 1).ToString("D4", CultureInfo.InvariantCulture),
                command.Title.Value!,
                detected,
                command.Jurisdiction.Value!,
                command.Severity.Value!,
                command.RiskToRightsAndFreedoms.Value!);
            Apply(incident, command with { DetectedAt = default, Title = default, Jurisdiction = default, Severity = default, RiskToRightsAndFreedoms = default });
            await incidents.AddAsync(incident, cancellationToken).ConfigureAwait(false);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<DataBreachIncidentDto>(incident);
    }
}
