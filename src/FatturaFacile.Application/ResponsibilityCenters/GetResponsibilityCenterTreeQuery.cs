// <copyright file="GetResponsibilityCenterTreeQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ResponsibilityCenters;

/// <summary>Gets the hierarchy of all centers.</summary>
public sealed record GetResponsibilityCenterTreeQuery : IQuery<IReadOnlyList<ResponsibilityCenterNodeDto>>;
