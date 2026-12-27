// <copyright file="PlaceholderDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Communication;

/// <summary>A placeholder a template can use.</summary>
/// <param name="Name">The name.</param>
/// <param name="Group">The group.</param>
/// <param name="Sample">The sample value.</param>
/// <param name="Description">The localized description.</param>
public sealed record PlaceholderDto(string Name, string Group, string Sample, string Description);
