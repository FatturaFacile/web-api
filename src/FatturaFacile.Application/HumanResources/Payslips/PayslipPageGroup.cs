// <copyright file="PayslipPageGroup.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.Payslips;

/// <summary>The pages of one employee.</summary>
/// <param name="EmployeeId">The employee.</param>
/// <param name="MatchedIdentifierType">The identifier that was found.</param>
/// <param name="Pages">The pages, counted from 1.</param>
public sealed record PayslipPageGroup(Guid EmployeeId, string MatchedIdentifierType, IReadOnlyList<int> Pages);
