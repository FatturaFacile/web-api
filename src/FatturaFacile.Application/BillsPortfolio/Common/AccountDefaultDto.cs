// <copyright file="AccountDefaultDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.BillsPortfolio.Common;

/// <summary>The account a posting role uses.</summary>
/// <param name="Role">The role.</param>
/// <param name="AccountCode">The account code.</param>
/// <param name="AccountName">The account name.</param>
/// <param name="AccountType">The account type.</param>
/// <param name="NormalBalance">The normal balance.</param>
/// <param name="IsActive">Whether the account is used.</param>
/// <param name="IsCustom">Whether the company chose it.</param>
public sealed record AccountDefaultDto(string Role, string AccountCode, string AccountName, string AccountType, string NormalBalance, bool IsActive, bool IsCustom);
