// <copyright file="CreateDossierCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.HumanResources.Dossier;

/// <summary>Creates an employee dossier.</summary>
public sealed record CreateDossierCommand : DossierFields, ICommand<EmployeeDossierDto>, ITransactionalRequest;
