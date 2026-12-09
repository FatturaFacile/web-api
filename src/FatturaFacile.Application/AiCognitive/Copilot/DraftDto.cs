// <copyright file="DraftDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AiCognitive.Copilot;

/// <summary>
/// A drafted business e-mail. Nothing is sent: the user reviews the text.
/// </summary>
/// <param name="Subject">The subject line, at most 200 characters.</param>
/// <param name="Body">The body.</param>
/// <param name="Locale">The language of the text.</param>
public sealed record DraftDto(string Subject, string Body, string Locale);
