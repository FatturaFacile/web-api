// <copyright file="GlAccountInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ItalianPayroll;

/// <summary>The ledger account of a role of the monthly payroll entry.</summary>
/// <param name="Role">The role.</param>
/// <param name="AccountId">The ledger account.</param>
public sealed record GlAccountInput(string? Role, Guid? AccountId);
