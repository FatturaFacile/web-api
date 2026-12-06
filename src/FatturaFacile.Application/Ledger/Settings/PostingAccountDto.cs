// <copyright file="PostingAccountDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ledger.Settings;

/// <summary>
/// The account that serves a posting role and where the choice comes from.
/// </summary>
/// <param name="AccountId">The account identifier, or <see langword="null"/> when no account serves the role.</param>
/// <param name="AccountCode">The account code.</param>
/// <param name="AccountName">The account name.</param>
/// <param name="Source">"settings" for an account chosen in the ledger settings, "preferences" for one named by the tenant preferences.</param>
public sealed record PostingAccountDto(Guid? AccountId, string? AccountCode, string? AccountName, string? Source);
