// <copyright file="GetDossierQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.HumanResources.Dossier;

/// <summary>Reads one dossier.</summary>
/// <param name="Id">The employee.</param>
public sealed record GetDossierQuery(Guid Id) : IRequest<EmployeeDossierDto>;
