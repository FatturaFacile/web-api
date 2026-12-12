// <copyright file="F24IssueDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Treasury.F24;

/// <summary>A problem of a delegation with its translated message.</summary>
/// <param name="Path">The field.</param>
/// <param name="Code">The code.</param>
/// <param name="Params">The values of the message.</param>
/// <param name="Message">The message.</param>
public sealed record F24IssueDto(
    string Path,
    string Code,
    IReadOnlyDictionary<string, object?> Params,
    string Message);
