// <copyright file="GetCustomsDocumentQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Customs.Documents;

/// <summary>Renders a document of a declaration. They are working documents of the company, not documents of customs.</summary>
/// <param name="Id">The declaration.</param>
/// <param name="Kind">The document, see <see cref="CustomsDocumentKinds"/>.</param>
/// <param name="Language">The language pair: it_en (default), it_de or it_fr.</param>
public sealed record GetCustomsDocumentQuery(Guid Id, string Kind, string? Language = null) : IRequest<CustomsFile>;
