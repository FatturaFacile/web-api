// <copyright file="SurveyVoiceFile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CustomerSatisfaction;

/// <summary>
/// A stored voice note.
/// </summary>
/// <param name="Content">The audio.</param>
/// <param name="ContentType">The content type.</param>
public sealed record SurveyVoiceFile(ReadOnlyMemory<byte> Content, string ContentType);
