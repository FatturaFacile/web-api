// <copyright file="GetOwnDossierQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>The dossier of the signed-in supplier.</summary>
/// <param name="Token">The session token.</param>
public sealed record GetOwnDossierQuery(string? Token) : IRequest<PortalDossierDto>;
