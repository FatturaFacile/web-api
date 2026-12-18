// <copyright file="UpdateShiftCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.HumanResources.Shifts;

/// <summary>Moves a shift: a published shift goes back to draft and leaves the plan of the employee until the next publication.</summary>
public sealed record UpdateShiftCommand : ShiftFields, ICommand<ShiftDto>, ITransactionalRequest
{
    /// <summary>Gets the shift.</summary>
    public Guid Id { get; init; }
}
