// <copyright file="GetOpenItemHistoryQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Payables;

/// <summary>
/// Gets the audit history of a supplier open item, oldest first.
/// </summary>
/// <param name="ItemId">The item.</param>
public sealed record GetOpenItemHistoryQuery(Guid ItemId) : IQuery<IReadOnlyList<OpenItemEventDto>>;
