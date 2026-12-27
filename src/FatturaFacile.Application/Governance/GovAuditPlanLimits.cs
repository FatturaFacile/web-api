// <copyright file="GovAuditPlanLimits.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Governance;

namespace FatturaFacile.Application.Governance;

/// <summary>The text limits of audit plans and obligations.</summary>
public static class GovAuditPlanLimits
{
    /// <summary>Maximum length of titles and references.</summary>
    public const int TitleMaxLength = GovRisk.TitleMaxLength;

    /// <summary>Maximum length of the long texts.</summary>
    public const int TextMaxLength = GovRisk.TextMaxLength;
}
