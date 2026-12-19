// <copyright file="TravelEmployeeDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Travel;

/// <summary>The travelling employee of a trip.</summary>
/// <param name="Id">The user.</param>
/// <param name="Name">The name.</param>
public sealed record TravelEmployeeDto(Guid Id, string Name);
