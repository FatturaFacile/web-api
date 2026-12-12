// <copyright file="F24Issue.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Treasury.F24;

/// <summary>A problem of a delegation.</summary>
/// <param name="Path">The field.</param>
/// <param name="Code">The code.</param>
/// <param name="Params">The values of the message.</param>
public sealed record F24Issue(
    string Path,
    string Code,
    IReadOnlyDictionary<string, object?> Params);
