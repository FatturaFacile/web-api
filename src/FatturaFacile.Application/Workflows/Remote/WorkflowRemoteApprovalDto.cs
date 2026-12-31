// <copyright file="WorkflowRemoteApprovalDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Workflows.Remote;

/// <summary>What the confirmation page shows.</summary>
public sealed record WorkflowRemoteApprovalDto
{
    /// <summary>Gets a value indicating whether the password or code is asked again.</summary>
    public bool RequiresReauth { get; init; }

    /// <summary>Gets the number or title of the document.</summary>
    public string? SubjectLabel { get; init; }

    /// <summary>Gets the subject type.</summary>
    public string SubjectType { get; init; } = string.Empty;

    /// <summary>Gets the amount.</summary>
    public decimal? Amount { get; init; }

    /// <summary>Gets the currency.</summary>
    public string? Currency { get; init; }

    /// <summary>Gets who asked for the approval.</summary>
    public string? RequesterName { get; init; }

    /// <summary>Gets who the link was issued to.</summary>
    public string? ApproverName { get; init; }

    /// <summary>Gets the decision the link takes.</summary>
    public string Action { get; init; } = string.Empty;

    /// <summary>Gets the expiry.</summary>
    public DateTime ExpiresAt { get; init; }
}
