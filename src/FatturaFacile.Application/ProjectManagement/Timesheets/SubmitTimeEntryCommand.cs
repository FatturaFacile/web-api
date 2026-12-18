// <copyright file="SubmitTimeEntryCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProjectManagement.Timesheets;

/// <summary>Sends one draft or rejected entry for approval.</summary>
/// <param name="Id">The entry.</param>
public sealed record SubmitTimeEntryCommand(Guid Id) : ICommand<TimeEntryDto>, ITransactionalRequest;
