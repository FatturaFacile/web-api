// <copyright file="UpdateDepartmentCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.HumanResources.Organization;

/// <summary>Changes a department; only the sent values change.</summary>
public sealed record UpdateDepartmentCommand : DepartmentFields, ICommand<DepartmentDto>, ITransactionalRequest
{
    /// <summary>Gets the department.</summary>
    public Guid Id { get; init; }
}
