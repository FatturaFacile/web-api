// <copyright file="GetClosingWorkflowQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.Closing;

/// <summary>
/// Reads the status of the year-end closing workflow of a fiscal year in a ledger book.
/// </summary>
/// <param name="Id">The fiscal year identifier.</param>
/// <param name="Ledger">The ledger book ("01", "02", "03", "statutory", "tax" or "ifrs"); the statutory book when empty.</param>
public sealed record GetClosingWorkflowQuery(Guid Id, string? Ledger) : IQuery<YearEndWorkflowStatusDto>;
