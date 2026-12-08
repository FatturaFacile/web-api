// <copyright file="ListItalianVatSectionsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ItalianVat.Sections;

/// <summary>
/// Lists the sectionals ("GET /api/v1/italian-vat/sections").
/// </summary>
/// <param name="RegisterType">An optional register; an unknown one matches nothing.</param>
public sealed record ListItalianVatSectionsQuery(string? RegisterType = null) : IQuery<IReadOnlyList<ItalianVatSectionDto>>;
