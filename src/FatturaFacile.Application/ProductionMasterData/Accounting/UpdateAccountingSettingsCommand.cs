// <copyright file="UpdateAccountingSettingsCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProductionMasterData.Accounting;

/// <summary>Changes the account codes; an empty code goes back to the default.</summary>
/// <param name="Codes">The sent codes by role.</param>
public sealed record UpdateAccountingSettingsCommand(IReadOnlyDictionary<string, Optional<string?>> Codes)
    : ICommand<AccountingSettingsDto>, ITransactionalRequest;
