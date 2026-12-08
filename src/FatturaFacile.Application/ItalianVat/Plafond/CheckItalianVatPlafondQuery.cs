// <copyright file="CheckItalianVatPlafondQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ItalianVat.Plafond;

/// <summary>
/// Checks a sale without VAT against the declarations of intent of the customer; nothing is saved.
/// </summary>
/// <param name="ContactId">The customer.</param>
/// <param name="Date">The date of the operation.</param>
/// <param name="Amount">The amount.</param>
/// <param name="DeclarationId">The chosen declaration.</param>
public sealed record CheckItalianVatPlafondQuery(Guid? ContactId, DateOnly? Date, decimal? Amount, Guid? DeclarationId) : IQuery<ItalianVatPlafondCheckDto>;
