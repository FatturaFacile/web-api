// <copyright file="ContractAlertStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.ContractRegister;

/// <summary>
/// The states of a contract alert.
/// </summary>
public static class ContractAlertStatuses
{
    /// <summary>The alert waits for somebody to look at it.</summary>
    public const string Open = "open";

    /// <summary>Somebody acknowledged the alert.</summary>
    public const string Acknowledged = "acknowledged";
}
