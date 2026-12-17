// <copyright file="UpdateSalaryComponentCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.HumanResources.Contracts;

/// <summary>Changes a salary component of the active contract.</summary>
public sealed record UpdateSalaryComponentCommand : SalaryComponentFields, ICommand<SalaryComponentDto>, ITransactionalRequest
{
    /// <summary>Gets the component.</summary>
    public Guid Id { get; init; }
}
