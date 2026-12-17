// <copyright file="CreateEmergencyContactCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.HumanResources.MasterData;

/// <summary>Adds an emergency contact.</summary>
public sealed record CreateEmergencyContactCommand : EmergencyContactFields, ICommand<EmergencyContactDto>, ITransactionalRequest
{
    /// <summary>Gets the employee.</summary>
    public Guid EmployeeId { get; init; }
}
