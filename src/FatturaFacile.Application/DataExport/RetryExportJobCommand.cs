// <copyright file="RetryExportJobCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.DataExport;

/// <summary>Queues a failed export again.</summary>
/// <param name="Id">The export.</param>
public sealed record RetryExportJobCommand(Guid Id) : ICommand<ExportJobDto>, ITransactionalRequest;
