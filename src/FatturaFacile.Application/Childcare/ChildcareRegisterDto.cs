// <copyright file="ChildcareRegisterDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Childcare;

/// <summary>The monthly register.</summary>
/// <param name="Month">The month, yyyy-MM.</param>
/// <param name="Children">The children, by name.</param>
public sealed record ChildcareRegisterDto(string Month, IReadOnlyList<ChildcareRegisterChildDto> Children);
