// <copyright file="CreateResidencePermitCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.HumanResources.MasterData;

/// <summary>Records a residence permit.</summary>
public sealed record CreateResidencePermitCommand : ResidencePermitFields, ICommand<ResidencePermitDto>, ITransactionalRequest
{
    /// <summary>Gets the employee.</summary>
    public Guid EmployeeId { get; init; }
}
