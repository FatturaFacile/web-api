// <copyright file="DecideApprovalStepCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.LeaveManagement;

/// <summary>Approves or rejects the open approval step of a request; only its approver, or a substitute with an active delegation, may decide.</summary>
public sealed record DecideApprovalStepCommand : ICommand<LmRequestDto>, ITransactionalRequest
{
    /// <summary>Gets the request.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the decision: approve or reject.</summary>
    public string? Decision { get; init; }

    /// <summary>Gets the comment; required for a rejection.</summary>
    public string? Comment { get; init; }
}
