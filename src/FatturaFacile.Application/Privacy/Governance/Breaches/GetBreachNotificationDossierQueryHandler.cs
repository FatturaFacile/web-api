// <copyright file="GetBreachNotificationDossierQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Privacy;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Privacy.Governance.Breaches;

/// <summary>
/// Handles <see cref="GetBreachNotificationDossierQuery"/> (Laravel "BreachIncidentService::dossier").
/// </summary>
/// <param name="incidents">The incident repository.</param>
/// <param name="tenants">The tenant repository.</param>
/// <param name="tenantProvider">The active tenant.</param>
/// <param name="clock">The clock.</param>
public sealed class GetBreachNotificationDossierQueryHandler(IRepository<DataBreachIncident> incidents, IRepository<Tenant> tenants, ITenantProvider tenantProvider, IDateTimeProvider clock)
    : IRequestHandler<GetBreachNotificationDossierQuery, BreachDossierDto>
{
    /// <inheritdoc/>
    public Task<BreachDossierDto> Handle(GetBreachNotificationDossierQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Id, cancellationToken);
    }

    private async Task<BreachDossierDto> HandleCoreAsync(Guid id, CancellationToken cancellationToken)
    {
        var incident = await incidents.GetByIdAsync(id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(DataBreachIncident), id);
        var tenant = tenantProvider.TenantId is { } tenantId ? await tenants.GetByIdAsync(tenantId, cancellationToken).ConfigureAwait(false) : null;
        var facts = new BreachDossierFactsDto(
            incident.IncidentCode,
            tenant?.LegalName ?? string.Empty,
            incident.Title,
            incident.Description,
            incident.DetectedAt,
            incident.NotificationDeadline72h,
            incident.Severity,
            incident.RiskToRightsAndFreedoms,
            incident.AffectedSubjectsCount,
            incident.AffectedDataCategories,
            incident.ContainmentMeasures,
            incident.RemediationPlan,
            incident.AuthorityNotifiedAt is null && incident.NotificationDeadline72h < clock.UtcNow);
        return new BreachDossierDto(facts, BreachAuthorities.For(incident.Jurisdiction));
    }
}
