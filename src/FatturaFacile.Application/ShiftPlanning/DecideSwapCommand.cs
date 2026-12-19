// <copyright file="DecideSwapCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ShiftPlanning;

/// <summary>The second step of the swap approval: the manager approves or rejects. Approving re-validates both employees and exchanges the shifts.</summary>
public sealed record DecideSwapCommand : ICommand<RosterSwapDto>, ITransactionalRequest
{
    /// <summary>Gets the swap request.</summary>
    public Guid SwapId { get; init; }

    /// <summary>Gets the decision: approve or reject.</summary>
    public string? Decision { get; init; }

    /// <summary>Gets the reason of a rejection; required to reject.</summary>
    public string? RejectionReason { get; init; }
}
