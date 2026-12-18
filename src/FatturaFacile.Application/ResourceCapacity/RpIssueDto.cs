// <copyright file="RpIssueDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ResourceCapacity;

/// <summary>A non blocking finding: a stable code the clients translate and the values to put in its message.</summary>
/// <param name="Code">The code.</param>
/// <param name="Params">The values of the message.</param>
public sealed record RpIssueDto(string Code, IReadOnlyDictionary<string, object?> Params);
