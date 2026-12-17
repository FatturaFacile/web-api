// <copyright file="AttachNonconformityEvidenceCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Quality.Evidence;

/// <summary>Attaches a file to an open non-conformity.</summary>
/// <param name="Id">The non-conformity.</param>
/// <param name="File">The file.</param>
/// <param name="Caption">The caption.</param>
public sealed record AttachNonconformityEvidenceCommand(Guid Id, EvidenceFile? File, string? Caption) : ICommand<EvidenceDto>, ITransactionalRequest;
