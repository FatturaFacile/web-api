// <copyright file="GovPersonDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Governance;

/// <summary>A reference to a person.</summary>
/// <param name="Id">The user.</param>
/// <param name="Name">The name.</param>
public sealed record GovPersonDto(Guid Id, string Name);
