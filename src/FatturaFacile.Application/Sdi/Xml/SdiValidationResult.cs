// <copyright file="SdiValidationResult.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Sdi.Xml;

/// <summary>
/// The findings of the pre-flight: errors block the file, warnings do not.
/// </summary>
public sealed class SdiValidationResult
{
    private readonly List<SdiValidationIssue> _errors = [];
    private readonly List<SdiValidationIssue> _warnings = [];

    /// <summary>Gets the blocking findings.</summary>
    public IReadOnlyList<SdiValidationIssue> Errors => _errors;

    /// <summary>Gets the other findings.</summary>
    public IReadOnlyList<SdiValidationIssue> Warnings => _warnings;

    /// <summary>
    /// Adds a blocking finding.
    /// </summary>
    /// <param name="code">The code.</param>
    /// <param name="path">Where in the file.</param>
    /// <param name="parameters">The values of the message.</param>
    public void Error(string code, string path = "", params (string Name, object? Value)[] parameters) => _errors.Add(Issue(code, path, parameters));

    /// <summary>
    /// Adds a warning.
    /// </summary>
    /// <param name="code">The code.</param>
    /// <param name="path">Where in the file.</param>
    /// <param name="parameters">The values of the message.</param>
    public void Warning(string code, string path = "", params (string Name, object? Value)[] parameters) => _warnings.Add(Issue(code, path, parameters));

    private static SdiValidationIssue Issue(string code, string path, (string Name, object? Value)[] parameters) =>
        new(code, path, parameters.ToDictionary(p => p.Name, p => p.Value, StringComparer.Ordinal));
}
