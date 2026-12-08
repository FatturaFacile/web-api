// <copyright file="SdiValidationIssue.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Sdi.Xml;

/// <summary>
/// One finding of the pre-flight.
/// </summary>
/// <param name="Code">The SDI error code, or a symbolic code.</param>
/// <param name="Path">Where in the file.</param>
/// <param name="Params">The values of the message.</param>
public sealed record SdiValidationIssue(string Code, string Path, IReadOnlyDictionary<string, object?> Params);
