// <copyright file="UpsertTranslationCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.LocalizationAdmin;

/// <summary>Creates or changes the override of one text.</summary>
/// <param name="Key">The key, "group.key".</param>
/// <param name="Locale">The locale.</param>
/// <param name="Value">The text.</param>
public sealed record UpsertTranslationCommand(string Key, string? Locale, string? Value) : IRequest<TranslationRowDto>;
