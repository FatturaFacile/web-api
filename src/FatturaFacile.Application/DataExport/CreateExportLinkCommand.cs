// <copyright file="CreateExportLinkCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.DataExport;

/// <summary>Issues the download link of an export.</summary>
/// <param name="Id">The export.</param>
public sealed record CreateExportLinkCommand(Guid Id) : ICommand<ExportLinkDto>, ITransactionalRequest;
