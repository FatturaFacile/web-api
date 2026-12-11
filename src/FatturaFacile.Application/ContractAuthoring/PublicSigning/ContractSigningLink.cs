// <copyright file="ContractSigningLink.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ContractAuthoring;

namespace FatturaFacile.Application.ContractAuthoring.PublicSigning;

/// <summary>
/// What a signing link opens: the request, the signer the link belongs to and the company that asks for the signature.
/// </summary>
/// <param name="Request">The tracked request.</param>
/// <param name="Signer">The tracked signer.</param>
/// <param name="Token">The token of the link, trimmed.</param>
/// <param name="CompanyName">The name of the company.</param>
public sealed record ContractSigningLink(ContractSignatureRequest Request, ContractSigner Signer, string Token, string CompanyName);
