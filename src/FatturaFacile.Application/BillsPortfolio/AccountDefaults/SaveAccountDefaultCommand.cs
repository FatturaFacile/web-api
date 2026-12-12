// <copyright file="SaveAccountDefaultCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.BillsPortfolio.Common;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.BillsPortfolio.AccountDefaults;

/// <summary>Points a posting role at a ledger account of the company.</summary>
public sealed record SaveAccountDefaultCommand : ICommand<AccountDefaultDto>, ITransactionalRequest
{
    /// <summary>Gets the posting role.</summary>
    public string Role { get; init; } = string.Empty;

    /// <summary>Gets the account code.</summary>
    public Optional<string?> AccountCode { get; init; }

    /// <summary>Gets the account name.</summary>
    public Optional<string?> AccountName { get; init; }

    /// <summary>Gets the account type.</summary>
    public Optional<string?> AccountType { get; init; }

    /// <summary>Gets the normal balance.</summary>
    public Optional<string?> NormalBalance { get; init; }

    /// <summary>Gets whether the account is used.</summary>
    public Optional<bool?> IsActive { get; init; }
}
