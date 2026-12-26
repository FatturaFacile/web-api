// <copyright file="WorkflowTokenOptions.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Workflows.Remote;

/// <summary>The settings of the single-use approval links (configuration section "Workflows:Tokens").</summary>
public sealed class WorkflowTokenOptions
{
    /// <summary>The configuration section name.</summary>
    public const string SectionName = "Workflows:Tokens";

    /// <summary>Gets or sets how long a link works.</summary>
    public int TtlHours { get; set; } = 72;

    /// <summary>Gets or sets the amount above which the approver proves the password or code again; 0 asks always.</summary>
    public decimal ReauthThreshold { get; set; } = 5000m;
}
