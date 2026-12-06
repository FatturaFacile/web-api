// <copyright file="ReverseGrIrClosingCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Procurement.GrIrClosings;

/// <summary>
/// Reverses the accrual of a GR/IR closing now, or on the given date, when the automatic reversal is still pending.
/// </summary>
/// <param name="Id">The closing.</param>
/// <param name="Reason">The reason (at most 500 characters).</param>
/// <param name="ReversalDate">The day of the reversal; it must be after the end of the period.</param>
public sealed record ReverseGrIrClosingCommand(Guid Id, string? Reason, DateOnly? ReversalDate) : ICommand<GrIrClosingRunDto>, ITransactionalRequest;
