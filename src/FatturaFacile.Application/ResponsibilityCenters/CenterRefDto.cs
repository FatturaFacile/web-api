// <copyright file="CenterRefDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ResponsibilityCenters;

/// <summary>The identity of a center in a profit and loss.</summary>
/// <param name="Id">The identifier.</param>
/// <param name="Code">The code.</param>
/// <param name="Name">The name.</param>
/// <param name="CenterType">The type.</param>
/// <param name="Currency">The currency.</param>
/// <param name="ParentId">The parent.</param>
public sealed record CenterRefDto(Guid Id, string Code, string Name, string CenterType, string Currency, Guid? ParentId);
