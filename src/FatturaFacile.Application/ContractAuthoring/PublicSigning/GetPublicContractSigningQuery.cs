// <copyright file="GetPublicContractSigningQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ContractAuthoring.PublicSigning;

/// <summary>
/// Shows the signing page behind a link: the text to sign, the signers and whether it is the turn of the holder of the link. There is
/// no session, the token is the credential.
/// </summary>
/// <param name="Token">The token of the link.</param>
public sealed record GetPublicContractSigningQuery(string? Token) : IQuery<PublicContractSigningDto>;
