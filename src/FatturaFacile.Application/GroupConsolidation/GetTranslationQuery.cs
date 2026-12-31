// <copyright file="GetTranslationQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.GroupConsolidation;

/// <summary>Reads the translation worksheets of the last run.</summary>
/// <param name="PerimeterId">The perimeter.</param>
/// <param name="IncludeLines">Whether the rows are included.</param>
public sealed record GetTranslationQuery(Guid PerimeterId, bool IncludeLines)
    : IQuery<IReadOnlyList<TranslationDto>>;
