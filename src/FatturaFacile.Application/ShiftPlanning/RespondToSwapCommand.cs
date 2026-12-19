// <copyright file="RespondToSwapCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ShiftPlanning;

/// <summary>The first step of the swap approval: the colleague accepts or declines. Accepting is checked against the colleague's own plan.</summary>
public sealed record RespondToSwapCommand : ICommand<RosterSwapDto>, ITransactionalRequest
{
    /// <summary>Gets the swap request.</summary>
    public Guid SwapId { get; init; }

    /// <summary>Gets the answer: approve or reject.</summary>
    public string? Decision { get; init; }
}
