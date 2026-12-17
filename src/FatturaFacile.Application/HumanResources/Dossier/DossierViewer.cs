// <copyright file="DossierViewer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.Dossier;

/// <summary>What the current user may see.</summary>
/// <param name="UserId">The user.</param>
/// <param name="Sensitive">Whether sensitive data is allowed.</param>
/// <param name="Team">Whether team access is granted.</param>
public sealed record DossierViewer(Guid? UserId, bool Sensitive, bool Team);
