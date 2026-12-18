// <copyright file="ApproveTimeEntryCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProjectManagement.Timesheets;

/// <summary>Approves one submitted entry and books its labour cost.</summary>
/// <param name="Id">The entry.</param>
public sealed record ApproveTimeEntryCommand(Guid Id) : ICommand<TimeEntryDto>, ITransactionalRequest;
