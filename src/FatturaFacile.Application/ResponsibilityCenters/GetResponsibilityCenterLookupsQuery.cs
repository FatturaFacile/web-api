// <copyright file="GetResponsibilityCenterLookupsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ResponsibilityCenters;

/// <summary>Gets the lookups of the screens.</summary>
public sealed record GetResponsibilityCenterLookupsQuery : IQuery<ResponsibilityCenterLookupsDto>;
