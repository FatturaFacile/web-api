// <copyright file="DeleteExportScheduleCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.DataExport;

/// <summary>Deletes a recurring export; the history stays.</summary>
/// <param name="Id">The schedule.</param>
public sealed record DeleteExportScheduleCommand(Guid Id) : ICommand<bool>, ITransactionalRequest;
