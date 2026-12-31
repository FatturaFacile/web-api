// <copyright file="RunDueExportScheduleCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.DataExport;

/// <summary>Queues the export of a due schedule and moves it to its next day, in one transaction.</summary>
/// <param name="Id">The schedule.</param>
public sealed record RunDueExportScheduleCommand(Guid Id) : ICommand<bool>, ITransactionalRequest;
