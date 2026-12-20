// <copyright file="RollbackPrintTemplateCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.PrintDesigner;

/// <summary>Restores an earlier version of a template as a new version; the history is never rewritten.</summary>
/// <param name="Id">The template.</param>
/// <param name="VersionNumber">The number of the version to restore.</param>
/// <param name="ChangeSummary">What changed; "Rollback to version n" by default.</param>
public sealed record RollbackPrintTemplateCommand(Guid Id, int VersionNumber, string? ChangeSummary) : ICommand<PrintTemplateDetailDto>, ITransactionalRequest;
