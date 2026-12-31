// <copyright file="GetJournalQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.GroupConsolidation;

/// <summary>Reads a journal with its lines.</summary>
/// <param name="JournalId">The journal.</param>
public sealed record GetJournalQuery(Guid JournalId)
    : IQuery<JournalDto>;
