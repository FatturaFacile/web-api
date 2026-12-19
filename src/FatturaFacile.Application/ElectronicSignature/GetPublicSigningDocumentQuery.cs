// <copyright file="GetPublicSigningDocumentQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.ElectronicSignature;

/// <summary>Downloads the document a recipient is asked to sign, or the signed document once the envelope is complete.</summary>
/// <param name="Token">The token of the link.</param>
/// <param name="Ip">The network address of the visitor.</param>
/// <param name="UserAgent">The browser of the visitor.</param>
public sealed record GetPublicSigningDocumentQuery(string? Token, string? Ip, string? UserAgent) : IRequest<SignatureFile>;
