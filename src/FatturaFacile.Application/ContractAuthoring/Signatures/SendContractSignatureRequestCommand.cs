// <copyright file="SendContractSignatureRequestCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ContractAuthoring.Common;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ContractAuthoring.Signatures;

/// <summary>
/// Hands a draft signature request to its provider. With the built-in provider every signer gets a personal signing token, shown
/// once in the answer; only its hash is stored.
/// </summary>
/// <param name="Id">The request.</param>
public sealed record SendContractSignatureRequestCommand(Guid Id) : ICommand<ContractSignatureSendResultDto>, ITransactionalRequest;
