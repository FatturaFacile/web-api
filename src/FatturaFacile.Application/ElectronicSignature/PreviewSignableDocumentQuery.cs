// <copyright file="PreviewSignableDocumentQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.ElectronicSignature;

/// <summary>Renders a business document the way it would be sent for signature, so that the sender can read it first.</summary>
/// <param name="SignableType">The kind of document.</param>
/// <param name="SignableId">The document.</param>
/// <param name="Locale">The language of the rendering; the language of the user when it is not given.</param>
public sealed record PreviewSignableDocumentQuery(string? SignableType, Guid? SignableId, string? Locale) : IRequest<SignatureFile>;
