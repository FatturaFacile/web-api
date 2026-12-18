// <copyright file="UpdateLeaveTypeCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.HumanResources.Leave;

/// <summary>Changes a leave type; only the sent values change and existing balances keep their hours.</summary>
public sealed record UpdateLeaveTypeCommand : LeaveTypeFields, ICommand<LeaveTypeDto>, ITransactionalRequest
{
    /// <summary>Gets the leave type.</summary>
    public Guid Id { get; init; }
}
