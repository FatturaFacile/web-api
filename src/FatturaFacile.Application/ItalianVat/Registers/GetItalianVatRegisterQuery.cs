// <copyright file="GetItalianVatRegisterQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ItalianVat.Registers;

/// <summary>
/// Shows a sectional of a period ("GET /api/v1/italian-vat/registers/{sectionId}").
/// </summary>
/// <param name="SectionId">The sectional.</param>
/// <param name="From">The first day.</param>
/// <param name="To">The last day.</param>
public sealed record GetItalianVatRegisterQuery(Guid SectionId, DateOnly? From, DateOnly? To) : IQuery<ItalianVatRegisterDto>;
