// <copyright file="GetApprovalInboxQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProjectManagement.Timesheets;

/// <summary>Reads what waits for the caller.</summary>
public sealed record GetApprovalInboxQuery : IQuery<ApprovalInboxDto>
{
    /// <summary>Gets pm, line_manager or all.</summary>
    public string? Scope { get; init; }
}
