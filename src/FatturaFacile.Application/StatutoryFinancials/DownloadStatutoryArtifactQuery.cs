// <copyright file="DownloadStatutoryArtifactQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.StatutoryFinancials;

/// <summary>The file of a document of a dossier.</summary>
/// <param name="Id">The dossier.</param>
/// <param name="ArtifactId">The document.</param>
public sealed record DownloadStatutoryArtifactQuery(Guid Id, Guid ArtifactId) : IQuery<ArtifactContentDto>;
