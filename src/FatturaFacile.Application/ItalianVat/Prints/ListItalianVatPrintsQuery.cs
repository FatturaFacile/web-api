// <copyright file="ListItalianVatPrintsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ItalianVat.Prints;

/// <summary>
/// Lists the definitive prints ("GET /api/v1/italian-vat/register-prints").
/// </summary>
/// <param name="SectionId">An optional sectional.</param>
/// <param name="Year">An optional year.</param>
public sealed record ListItalianVatPrintsQuery(Guid? SectionId = null, int? Year = null) : IQuery<IReadOnlyList<ItalianVatRegisterPrintDto>>;
