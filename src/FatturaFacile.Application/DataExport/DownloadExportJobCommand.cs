// <copyright file="DownloadExportJobCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.DataExport;

/// <summary>Reads the file of a signed link and records the download.</summary>
/// <param name="Id">The export.</param>
/// <param name="Signature">The signature of the link.</param>
public sealed record DownloadExportJobCommand(Guid Id, string? Signature) : ICommand<DataExportFile>, ITransactionalRequest;
