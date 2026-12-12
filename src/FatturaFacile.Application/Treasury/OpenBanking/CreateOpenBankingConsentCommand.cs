// <copyright file="CreateOpenBankingConsentCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Treasury.OpenBanking;

/// <summary>Asks the provider for access to an account.</summary>
public sealed record CreateOpenBankingConsentCommand : ICommand<OpenBankingConsentDto>, ITransactionalRequest
{
    /// <summary>Gets the IBAN of the account.</summary>
    public Optional<string?> Iban { get; init; }
}
