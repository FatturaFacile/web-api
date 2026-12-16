// <copyright file="PostEntryCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.FxHedging.Entries;

/// <summary>Posts a proposed accounting entry of a contract to the general ledger.</summary>
/// <param name="ContractId">The contract.</param>
/// <param name="EntryId">The entry.</param>
public sealed record PostEntryCommand(Guid ContractId, Guid EntryId) : ICommand<EntryDto>, ITransactionalRequest;
