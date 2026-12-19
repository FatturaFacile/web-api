// <copyright file="CertificationStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.HumanResources;

/// <summary>The statuses of a certification held by an employee.</summary>
public static class CertificationStatuses
{
    /// <summary>The certification is valid.</summary>
    public const string Active = "active";

    /// <summary>The certification expires within the alert horizon.</summary>
    public const string ExpiringSoon = "expiring_soon";

    /// <summary>The certification expired.</summary>
    public const string Expired = "expired";
}
