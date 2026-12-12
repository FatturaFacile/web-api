// <copyright file="AdrWarning.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.CrossDocks;

/// <summary>
/// A warning of the ADR assessment.
/// </summary>
/// <param name="Code">The code.</param>
/// <param name="Severity">The severity.</param>
/// <param name="Text">The text.</param>
public sealed record AdrWarning(string Code, string Severity, string Text);
