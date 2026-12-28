// <copyright file="SaveRecordTranslationsCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.LocalizationAdmin;

/// <summary>Sets the translated fields of a record; an emptied text is removed.</summary>
/// <param name="Resource">The resource.</param>
/// <param name="Id">The record.</param>
/// <param name="Translations">The texts by locale and field.</param>
public sealed record SaveRecordTranslationsCommand(string Resource, Guid Id, IReadOnlyDictionary<string, IReadOnlyDictionary<string, string?>>? Translations) : IRequest<RecordTranslationsDto>;
