// <copyright file="UnmatchedPageDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.Payslips;

/// <summary>A page that could not be given to an employee.</summary>
/// <param name="Page">The page, counted from 1.</param>
/// <param name="Snippet">The beginning of its text.</param>
public sealed record UnmatchedPageDto(int Page, string Snippet);
