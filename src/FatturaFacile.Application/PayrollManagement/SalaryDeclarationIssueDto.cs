// <copyright file="SalaryDeclarationIssueDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>A problem found in a salary declaration.</summary>
/// <param name="Code">The code of the problem.</param>
/// <param name="Message">The description.</param>
/// <param name="Path">The place in the document.</param>
public sealed record SalaryDeclarationIssueDto(string Code, string Message, string? Path);
