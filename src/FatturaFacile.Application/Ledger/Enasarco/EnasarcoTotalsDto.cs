// <copyright file="EnasarcoTotalsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ledger.Enasarco;

/// <summary>
/// The totals of a set of ENASARCO principal statements.
/// </summary>
/// <param name="Documents">The number of invoices.</param>
/// <param name="Commissions">The commissions.</param>
/// <param name="SubjectBase">The commissions subject to the contribution.</param>
/// <param name="AgentWithheld">The contribution withheld from the agents.</param>
/// <param name="PrincipalAmount">The contribution the principal bears.</param>
/// <param name="TotalDue">The total contribution due.</param>
public sealed record EnasarcoTotalsDto(int Documents, string Commissions, string SubjectBase, string AgentWithheld, string PrincipalAmount, string TotalDue);
