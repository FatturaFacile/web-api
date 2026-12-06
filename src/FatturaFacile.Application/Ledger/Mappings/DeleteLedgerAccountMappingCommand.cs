// <copyright file="DeleteLedgerAccountMappingCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.Mappings;

/// <summary>
/// Deletes a mapping ("DELETE /api/v1/general-ledger/account-mappings/{mapping}").
/// </summary>
/// <param name="Id">The mapping to delete.</param>
public sealed record DeleteLedgerAccountMappingCommand(Guid Id) : ICommand<bool>, ITransactionalRequest;
