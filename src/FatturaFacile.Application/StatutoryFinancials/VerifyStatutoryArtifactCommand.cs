// <copyright file="VerifyStatutoryArtifactCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.StatutoryFinancials;

/// <summary>Verifies the stored file of a document against its recorded hash.</summary>
/// <param name="Id">The dossier.</param>
/// <param name="ArtifactId">The document.</param>
public sealed record VerifyStatutoryArtifactCommand(Guid Id, Guid ArtifactId) : ICommand<StatutoryArtifactDto>, ITransactionalRequest;
