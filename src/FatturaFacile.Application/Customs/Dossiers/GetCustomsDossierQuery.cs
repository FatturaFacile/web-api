// <copyright file="GetCustomsDossierQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Customs.Dossiers;

/// <summary>Shows a dossier with its charges, files, deliveries and declarations.</summary>
/// <param name="Id">The dossier.</param>
public sealed record GetCustomsDossierQuery(Guid Id) : IRequest<CustomsDossierDto>;
