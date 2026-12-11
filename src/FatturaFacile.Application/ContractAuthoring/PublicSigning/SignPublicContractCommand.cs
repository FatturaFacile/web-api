// <copyright file="SignPublicContractCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ContractAuthoring.PublicSigning;

/// <summary>
/// The holder of a signing link signs the text; the last signature completes the request. Not transactional, like the signature
/// action behind it: an expired request is stored as expired although the signing is refused.
/// </summary>
/// <param name="Token">The token of the link.</param>
/// <param name="ClientIp">The address the signature came from; set by the API.</param>
public sealed record SignPublicContractCommand(string? Token, string? ClientIp) : ICommand<PublicContractSigningDto>;
