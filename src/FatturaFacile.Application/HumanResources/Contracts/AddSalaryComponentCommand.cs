// <copyright file="AddSalaryComponentCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.HumanResources.Contracts;

/// <summary>Adds a salary component to the active contract.</summary>
public sealed record AddSalaryComponentCommand : SalaryComponentFields, ICommand<SalaryComponentDto>, ITransactionalRequest
{
    /// <summary>Gets the contract.</summary>
    public Guid ContractId { get; init; }
}
