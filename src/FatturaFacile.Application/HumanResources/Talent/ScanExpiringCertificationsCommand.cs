// <copyright file="ScanExpiringCertificationsCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.HumanResources.Talent;

/// <summary>Marks the certifications that expire within the given days as expiring soon, and the ones past their date as expired, and counts the alerts.</summary>
public sealed record ScanExpiringCertificationsCommand : ICommand<CertificationScanDto>, ITransactionalRequest
{
    /// <summary>Gets the horizon, in days (30 when left out).</summary>
    public Optional<int?> WithinDays { get; init; }
}
