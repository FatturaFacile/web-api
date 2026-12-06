// <copyright file="RunGrIrClosingCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Procurement.GrIrClosings;

/// <summary>
/// Closes the GR/IR of a month. Idempotent per tenant and month: a month that is already closed returns its closing, also when a concurrent
/// request closed it first. It is not transactional: the closing is stored by a single save, and a transaction would be
/// poisoned by the unique violation of a lost race on PostgreSQL.
/// </summary>
/// <param name="Period">The month, as "yyyy-MM".</param>
public sealed record RunGrIrClosingCommand(string? Period) : ICommand<RunGrIrClosingResult>;
