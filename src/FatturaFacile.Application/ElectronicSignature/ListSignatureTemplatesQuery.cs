// <copyright file="ListSignatureTemplatesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.ElectronicSignature;

/// <summary>Lists the signature templates of the company, by kind of document and name.</summary>
public sealed record ListSignatureTemplatesQuery : IRequest<IReadOnlyList<SignatureTemplateDto>>;
