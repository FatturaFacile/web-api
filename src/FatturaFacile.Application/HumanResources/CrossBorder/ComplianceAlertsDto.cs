// <copyright file="ComplianceAlertsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.CrossBorder;

/// <summary>Items of human resources that need attention.</summary>
public sealed record ComplianceAlertsDto
{
    /// <summary>Gets the permits expiring within 90 days.</summary>
    public IReadOnlyList<ExpiringPermitDto> ExpiringPermits { get; init; } = [];

    /// <summary>Gets the contracts ending within 90 days.</summary>
    public IReadOnlyList<ExpiringContractDto> ExpiringContracts { get; init; } = [];

    /// <summary>Gets the remote work alerts.</summary>
    public IReadOnlyList<TeleworkAlertDto> TeleworkAlerts { get; init; } = [];

    /// <summary>Gets the change requests waiting for a review.</summary>
    public int PendingChangeRequests { get; init; }
}
