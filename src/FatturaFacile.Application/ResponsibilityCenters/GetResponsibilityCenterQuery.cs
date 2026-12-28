// <copyright file="GetResponsibilityCenterQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ResponsibilityCenters;

/// <summary>Gets one center.</summary>
/// <param name="Id">The center.</param>
public sealed record GetResponsibilityCenterQuery(Guid Id) : IQuery<ResponsibilityCenterDto>;
