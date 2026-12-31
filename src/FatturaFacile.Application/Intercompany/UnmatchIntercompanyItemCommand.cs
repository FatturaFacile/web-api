// <copyright file="UnmatchIntercompanyItemCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// Undoes the match of an item.
/// </summary>
/// <param name="Id">The item.</param>
public sealed record UnmatchIntercompanyItemCommand(Guid Id) : IRequest<IntercompanyReconciliationItemDto>;
