// <copyright file="RunClosingStageCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.Closing;

/// <summary>
/// Runs a stage of the year-end closing workflow of a fiscal year in a ledger book, or returns the stage when it was completed before.
/// </summary>
/// <param name="Id">The fiscal year identifier.</param>
/// <param name="Stage">The stage number, from 1 to 4.</param>
/// <param name="Ledger">The ledger book ("01", "02", "03", "statutory", "tax" or "ifrs"); the statutory book when empty.</param>
public sealed record RunClosingStageCommand(Guid Id, int Stage, string? Ledger) : ICommand<YearEndStageRunDto>, ITransactionalRequest;
