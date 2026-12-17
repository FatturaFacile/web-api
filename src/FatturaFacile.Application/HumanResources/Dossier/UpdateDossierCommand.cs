// <copyright file="UpdateDossierCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.HumanResources.Dossier;

/// <summary>Updates an employee dossier.</summary>
public sealed record UpdateDossierCommand : DossierFields, ICommand<EmployeeDossierDto>, ITransactionalRequest
{
    /// <summary>Gets the employee.</summary>
    public Guid Id { get; init; }
}
