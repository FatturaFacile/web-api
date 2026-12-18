// <copyright file="UpdateShiftTypeCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.HumanResources.Shifts;

/// <summary>Changes a shift type of the company; the existing shifts keep their instants.</summary>
public sealed record UpdateShiftTypeCommand : ShiftTypeFields, ICommand<ShiftTypeDto>, ITransactionalRequest
{
    /// <summary>Gets the shift type.</summary>
    public Guid Id { get; init; }
}
