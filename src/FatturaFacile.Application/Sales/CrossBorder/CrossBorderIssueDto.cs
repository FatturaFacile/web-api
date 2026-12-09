// <copyright file="CrossBorderIssueDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Sales.CrossBorder;

/// <summary>
/// A datum a cross-border document lacks.
/// </summary>
/// <param name="Code">What is missing.</param>
/// <param name="Line">The zero-based line, <see langword="null"/> for the header.</param>
public sealed record CrossBorderIssueDto(string Code, int? Line);
