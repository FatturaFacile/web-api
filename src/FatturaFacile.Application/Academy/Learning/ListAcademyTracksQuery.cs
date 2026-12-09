// <copyright file="ListAcademyTracksQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Academy.Common;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Academy.Learning;

/// <summary>
/// The learning tracks with the progress of the caller.
/// </summary>
/// <param name="Locale">The requested locale.</param>
public sealed record ListAcademyTracksQuery(string? Locale) : IQuery<IReadOnlyList<AcademyTrackDto>>, IAcademyLocaleRequest;
