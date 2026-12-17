// <copyright file="UpdateEmergencyContactCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.HumanResources.MasterData;

/// <summary>Changes an emergency contact.</summary>
public sealed record UpdateEmergencyContactCommand : EmergencyContactFields, ICommand<EmergencyContactDto>, ITransactionalRequest
{
    /// <summary>Gets the employee.</summary>
    public Guid EmployeeId { get; init; }

    /// <summary>Gets the contact.</summary>
    public Guid ContactId { get; init; }
}
