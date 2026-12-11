// <copyright file="SignContractSignatureRequestCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ContractAuthoring.Common;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ContractAuthoring.Signatures;

/// <summary>
/// Records the signature of the signer who holds a personal token. A sequential request needs the signers before to sign first and
/// the last signature completes the request. Not transactional: an expired request is stored as expired although the signing is refused.
/// </summary>
/// <param name="Id">The request.</param>
/// <param name="Token">The personal signing token of the signer.</param>
/// <param name="ClientIp">The address the signature came from; set by the API, never read from the body.</param>
public sealed record SignContractSignatureRequestCommand(Guid Id, string? Token, string? ClientIp) : ICommand<ContractSignatureRequestDto>;
