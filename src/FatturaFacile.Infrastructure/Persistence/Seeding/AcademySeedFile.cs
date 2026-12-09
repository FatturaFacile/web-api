// <copyright file="AcademySeedFile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Infrastructure.Persistence.Seeding;

/// <summary>
/// The shared Academy content.
/// </summary>
/// <param name="Tracks">The tracks with their missions.</param>
/// <param name="HelpArticles">The contextual help articles.</param>
public sealed record AcademySeedFile(IReadOnlyList<AcademySeedTrack> Tracks, IReadOnlyList<AcademySeedHelpArticle> HelpArticles);
