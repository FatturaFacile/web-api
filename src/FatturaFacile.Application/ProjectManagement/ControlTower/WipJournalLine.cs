// <copyright file="WipJournalLine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProjectManagement.ControlTower;

/// <summary>A journal line proposed by a work in progress valuation.</summary>
/// <param name="AccountCode">The account.</param>
/// <param name="AccountName">The name of the account.</param>
/// <param name="Debit">The debit.</param>
/// <param name="Credit">The credit.</param>
/// <param name="Description">The description.</param>
public sealed record WipJournalLine(string AccountCode, string AccountName, decimal Debit, decimal Credit, string Description);
