// <copyright file="ConsolidationAccount.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CorporateGroup;

/// <summary>The account a consolidated figure belongs to.</summary>
/// <param name="Code">The code, which groups the accounts of the companies.</param>
/// <param name="Name">The name.</param>
/// <param name="Type">The account type.</param>
/// <param name="NormalBalance">The normal balance side.</param>
public sealed record ConsolidationAccount(string Code, string Name, string Type, string NormalBalance);
