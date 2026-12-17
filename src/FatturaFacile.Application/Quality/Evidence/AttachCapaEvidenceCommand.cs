// <copyright file="AttachCapaEvidenceCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Quality.Evidence;

/// <summary>Attaches a file to an action.</summary>
/// <param name="Id">The action.</param>
/// <param name="File">The file.</param>
/// <param name="Caption">The caption.</param>
public sealed record AttachCapaEvidenceCommand(Guid Id, EvidenceFile? File, string? Caption) : ICommand<EvidenceDto>, ITransactionalRequest;
