// <copyright file="GetComplianceAlertsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.HumanResources.Dossier;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.CrossBorder;

/// <summary>Handles <see cref="GetComplianceAlertsQuery"/>.</summary>
/// <param name="employees">The employees dependency.</param>
/// <param name="profiles">The profiles dependency.</param>
/// <param name="contracts">The contracts dependency.</param>
/// <param name="requests">The requests dependency.</param>
/// <param name="access">The access dependency.</param>
public sealed class GetComplianceAlertsQueryHandler(IRepository<Employee> employees, IRepository<WorkPermitProfile> profiles, IRepository<EmploymentContract> contracts, IRepository<ProfileChangeRequest> requests, DossierAccess access) : IRequestHandler<GetComplianceAlertsQuery, ComplianceAlertsDto>
{
    /// <inheritdoc/>
    public Task<ComplianceAlertsDto> Handle(GetComplianceAlertsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private static ExpiringPermitDto Permit(WorkPermitProfile profile, string name) => new()
    {
        EmployeeId = profile.EmployeeId,
        EmployeeName = name,
        PermitType = profile.PermitType,
        PermitExpiryDate = profile.PermitExpiryDate!.Value,
    };

    private static ExpiringContractDto Contract(EmploymentContract item, string name) => new()
    {
        ContractId = item.Id,
        ContractNumber = item.ContractNumber,
        EmployeeId = item.EmployeeId,
        EmployeeName = name,
        EndDate = item.EndDate!.Value,
    };

    private static TeleworkAlertDto Telework(WorkPermitProfile profile, string name) => new()
    {
        EmployeeId = profile.EmployeeId,
        EmployeeName = name,
        PercentageYtd = TeleworkRules.Percentage(profile),
        AlertLevel = TeleworkRules.AlertLevel(profile),
    };

    private async Task<ComplianceAlertsDto> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var limit = access.Today.AddDays(90);
        var expiring = await profiles.ListAsync(x => x.PermitExpiryDate != null && x.PermitExpiryDate <= limit, cancellationToken).ConfigureAwait(false);
        var ending = await contracts.ListAsync(x => x.IsActive && x.EndDate != null && x.EndDate <= limit, cancellationToken).ConfigureAwait(false);
        var crossBorder = await profiles.ListAsync(x => x.PermitType == WorkPermitTypes.CrossBorder, cancellationToken).ConfigureAwait(false);
        var alerts = crossBorder.Where(x => !string.Equals(TeleworkRules.AlertLevel(x), "ok", StringComparison.Ordinal)).ToList();
        var ids = expiring.Select(x => x.EmployeeId).Concat(ending.Select(x => x.EmployeeId)).Concat(alerts.Select(x => x.EmployeeId)).Distinct().ToList();
        var names = (await employees.ListAsync(x => ids.Contains(x.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(x => x.Id, x => x.FullName);
        var pending = await requests.CountAsync(x => x.Status == ProfileChangeStatuses.Pending, cancellationToken).ConfigureAwait(false);
        return new ComplianceAlertsDto
        {
            ExpiringPermits = [.. expiring.Where(x => names.ContainsKey(x.EmployeeId)).OrderBy(x => x.PermitExpiryDate).Select(x => Permit(x, names[x.EmployeeId]))],
            ExpiringContracts = [.. ending.Where(x => names.ContainsKey(x.EmployeeId)).OrderBy(x => x.EndDate).Select(x => Contract(x, names[x.EmployeeId]))],
            TeleworkAlerts = [.. alerts.Where(x => names.ContainsKey(x.EmployeeId)).Select(x => Telework(x, names[x.EmployeeId]))],
            PendingChangeRequests = pending,
        };
    }
}
