// <copyright file="ListEntriesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.FxHedging.Entries;

/// <summary>Lists the accounting entries generated for a contract, by date.</summary>
/// <param name="ContractId">The contract.</param>
public sealed record ListEntriesQuery(Guid ContractId) : IQuery<IReadOnlyList<EntryDto>>;
