// <copyright file="ListCustomsDossierQuotesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Customs.Quotes;

/// <summary>Lists the quotes of a dossier.</summary>
/// <param name="DossierId">The dossier.</param>
public sealed record ListCustomsDossierQuotesQuery(Guid DossierId) : IQuery<IReadOnlyList<CustomsQuoteDto>>;
