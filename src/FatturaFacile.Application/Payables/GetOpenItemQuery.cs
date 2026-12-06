// <copyright file="GetOpenItemQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Payables;

/// <summary>
/// Gets one supplier open item of the supplier ledger with its cash-discount figures.
/// </summary>
/// <param name="ItemId">The item.</param>
/// <param name="AsOf">The raw day the cash discount is worked out at (a date); today when absent.</param>
public sealed record GetOpenItemQuery(Guid ItemId, string? AsOf) : IQuery<OpenItemDto>;
