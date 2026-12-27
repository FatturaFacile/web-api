// <copyright file="GovAuditStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Governance;

/// <summary>The states of an internal audit.</summary>
public static class GovAuditStatuses
{
    /// <summary>Not yet started.</summary>
    public const string Planned = "planned";

    /// <summary>Fieldwork.</summary>
    public const string InProgress = "in_progress";

    /// <summary>Findings being drafted.</summary>
    public const string Reporting = "reporting";

    /// <summary>Concluded.</summary>
    public const string Closed = "closed";

    /// <summary>Not carried out.</summary>
    public const string Cancelled = "cancelled";
}
