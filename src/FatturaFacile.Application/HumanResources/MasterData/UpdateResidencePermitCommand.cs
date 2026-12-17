// <copyright file="UpdateResidencePermitCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.HumanResources.MasterData;

/// <summary>Changes a residence permit.</summary>
public sealed record UpdateResidencePermitCommand : ResidencePermitFields, ICommand<ResidencePermitDto>, ITransactionalRequest
{
    /// <summary>Gets the employee.</summary>
    public Guid EmployeeId { get; init; }

    /// <summary>Gets the permit.</summary>
    public Guid PermitId { get; init; }
}
