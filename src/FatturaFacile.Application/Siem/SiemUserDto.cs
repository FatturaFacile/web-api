// <copyright file="SiemUserDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Siem;

/// <summary>A user that appears in a list.</summary>
public sealed record SiemUserDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the name.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Gets the e-mail.</summary>
    public string Email { get; init; } = string.Empty;
}
