// <copyright file="SaveGlAccountsCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ItalianPayroll;

/// <summary>Saves the ledger accounts of the roles of the monthly payroll entry; the result is every account saved, by role.</summary>
public sealed record SaveGlAccountsCommand : ICommand<IReadOnlyDictionary<string, Guid>>, ITransactionalRequest
{
    /// <summary>Gets the accounts.</summary>
    public IReadOnlyList<GlAccountInput>? Accounts { get; init; }
}
