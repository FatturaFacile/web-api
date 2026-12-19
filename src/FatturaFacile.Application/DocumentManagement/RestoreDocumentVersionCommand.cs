// <copyright file="RestoreDocumentVersionCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>Makes an earlier version the current one again: its file becomes a new version, so the history is kept.</summary>
/// <param name="Id">The document.</param>
/// <param name="VersionId">The version to restore.</param>
/// <param name="Comment">Why the version is restored.</param>
public sealed record RestoreDocumentVersionCommand(Guid Id, Guid VersionId, string? Comment) : ICommand<DmsDocumentVersionDto>, ITransactionalRequest;
