// <copyright file="CustomsValidationIssue.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Customs;

/// <summary>An error found in a declaration.</summary>
/// <param name="Field">The field.</param>
/// <param name="Message">What is wrong.</param>
public sealed record CustomsValidationIssue(string Field, string Message);
