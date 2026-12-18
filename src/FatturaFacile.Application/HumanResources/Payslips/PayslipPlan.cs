// <copyright file="PayslipPlan.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.Payslips;

/// <summary>How a payroll PDF is to be split.</summary>
/// <param name="Groups">The pages of every recognised employee.</param>
/// <param name="Unmatched">The pages to assign by hand.</param>
public sealed record PayslipPlan(IReadOnlyList<PayslipPageGroup> Groups, IReadOnlyList<UnmatchedPageDto> Unmatched);
