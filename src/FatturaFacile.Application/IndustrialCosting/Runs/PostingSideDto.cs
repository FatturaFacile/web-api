// <copyright file="PostingSideDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.IndustrialCosting.Runs;

/// <summary>A side of an analytical posting.</summary>
/// <param name="Type">The kind of object.</param>
/// <param name="Code">The code.</param>
public sealed record PostingSideDto(string Type, string Code);
