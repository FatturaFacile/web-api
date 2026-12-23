// <copyright file="IntrastatIssue.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Intrastat;

/// <summary>A reason a declaration cannot be validated, exported or transmitted.</summary>
/// <param name="Field">The field the issue is reported under, such as "lines.0.cn8_code".</param>
/// <param name="Message">The English message.</param>
public sealed record IntrastatIssue(string Field, string Message);
