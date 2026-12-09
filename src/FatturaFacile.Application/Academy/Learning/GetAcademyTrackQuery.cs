// <copyright file="GetAcademyTrackQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Academy.Common;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Academy.Learning;

/// <summary>
/// One learning track with the progress of the caller.
/// </summary>
/// <param name="TrackId">The track.</param>
/// <param name="Locale">The requested locale.</param>
public sealed record GetAcademyTrackQuery(Guid TrackId, string? Locale) : IQuery<AcademyTrackDto>, IAcademyLocaleRequest;
