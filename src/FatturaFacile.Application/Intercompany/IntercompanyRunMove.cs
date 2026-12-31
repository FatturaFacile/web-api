// <copyright file="IntercompanyRunMove.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// One transition of the workflow of a consolidation run.
/// </summary>
/// <param name="From">The status before.</param>
/// <param name="To">The target status.</param>
/// <param name="Action">The action: advance, lock, post or reopen.</param>
/// <param name="Reason">The reason of a reopening.</param>
/// <param name="UserId">Who makes it.</param>
public sealed record IntercompanyRunMove(string From, string To, string Action, string? Reason, Guid? UserId);
