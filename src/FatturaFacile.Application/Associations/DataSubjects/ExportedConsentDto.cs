// <copyright file="ExportedConsentDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Associations.DataSubjects;

/// <summary>A consent of the exported person.</summary>
/// <param name="Purpose">The purpose.</param>
/// <param name="Method">How it was given.</param>
/// <param name="TextVersion">The version of the text.</param>
/// <param name="GivenAt">When it was given.</param>
/// <param name="WithdrawnAt">When it was withdrawn.</param>
public sealed record ExportedConsentDto(string Purpose, string Method, string TextVersion, DateTime GivenAt, DateTime? WithdrawnAt);
