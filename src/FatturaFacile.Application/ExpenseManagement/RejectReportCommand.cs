// <copyright file="RejectReportCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ExpenseManagement;

/// <summary>Sends a submitted expense report back to its owner with a reason (managers).</summary>
/// <param name="Id">The report.</param>
/// <param name="Reason">Why the report is rejected.</param>
/// <param name="Comment">An optional comment kept in the history.</param>
public sealed record RejectReportCommand(Guid Id, string? Reason, string? Comment) : ICommand<ExpenseClaimDto>, ITransactionalRequest;
