// <copyright file="ListTemplatesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.DebtCollection.Templates;

/// <summary>Lists the notice texts; the caption sets of the documents are left out.</summary>
public sealed record ListTemplatesQuery : IQuery<IReadOnlyList<TemplateDto>>
{
    /// <summary>Gets the code to keep.</summary>
    public Optional<string?> Code { get; init; }

    /// <summary>Gets the language to keep.</summary>
    public Optional<string?> Locale { get; init; }
}
