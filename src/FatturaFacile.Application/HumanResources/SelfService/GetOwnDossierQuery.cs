// <copyright file="GetOwnDossierQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.HumanResources.Dossier;
using MediatR;

namespace FatturaFacile.Application.HumanResources.SelfService;

/// <summary>Reads the own dossier.</summary>
public sealed record GetOwnDossierQuery : IRequest<EmployeeDossierDto>;
