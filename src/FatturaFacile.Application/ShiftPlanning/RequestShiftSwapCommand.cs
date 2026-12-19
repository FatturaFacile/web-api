// <copyright file="RequestShiftSwapCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ShiftPlanning;

/// <summary>Offers an own shift to a colleague (optionally against one of the colleague's shifts) or, without a colleague, to every qualified colleague.</summary>
public sealed record RequestShiftSwapCommand : ICommand<RosterSwapDto>, ITransactionalRequest
{
    /// <summary>Gets the shift to offer.</summary>
    public Guid? ShiftAssignmentId { get; init; }

    /// <summary>Gets the colleague the shift is offered to, or null to offer it to every qualified colleague.</summary>
    public Guid? TargetPeerEmployeeId { get; init; }

    /// <summary>Gets the shift of the colleague to receive in exchange.</summary>
    public Guid? TargetShiftAssignmentId { get; init; }
}
