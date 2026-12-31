// <copyright file="GovAuditLimits.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Governance;

/// <summary>The size limits of an internal audit.</summary>
public static class GovAuditLimits
{
    /// <summary>The longest conclusion.</summary>
    public const int ConclusionMaxLength = 8000;

    /// <summary>The largest team besides the lead auditor.</summary>
    public const int TeamMaxSize = 30;
}
