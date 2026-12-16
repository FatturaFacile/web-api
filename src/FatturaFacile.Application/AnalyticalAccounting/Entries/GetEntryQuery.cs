// <copyright file="GetEntryQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AnalyticalAccounting.Entries;

/// <summary>Gets one analytical entry with its lines.</summary>
/// <param name="Id">The entry.</param>
public sealed record GetEntryQuery(Guid Id) : IQuery<EntryDto>;
