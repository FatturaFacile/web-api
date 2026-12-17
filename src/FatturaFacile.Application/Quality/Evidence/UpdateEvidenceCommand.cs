// <copyright file="UpdateEvidenceCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Quality.Evidence;

/// <summary>Changes the caption of an evidence; no caption clears it.</summary>
/// <param name="Id">The evidence.</param>
/// <param name="Caption">The caption.</param>
public sealed record UpdateEvidenceCommand(Guid Id, Optional<string?> Caption) : ICommand<EvidenceDto>, ITransactionalRequest;
