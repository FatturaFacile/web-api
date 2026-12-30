// <copyright file="RecordImpairmentCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.GroupConsolidation;

/// <summary>Records a write-down of the goodwill of an entity; the next run books it.</summary>
/// <param name="PerimeterId">The perimeter.</param>
/// <param name="NodeId">The entity.</param>
/// <param name="Amount">The write-down.</param>
/// <param name="Reason">Why.</param>
/// <param name="FiscalYear">The year; the one of the perimeter when not given.</param>
public sealed record RecordImpairmentCommand(Guid PerimeterId, Guid NodeId, decimal? Amount, string? Reason, int? FiscalYear)
    : ICommand<ImpairmentDto>, ITransactionalRequest;
