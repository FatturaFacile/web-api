// <copyright file="DeclineContractSignatureRequestCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ContractAuthoring.Common;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ContractAuthoring.Signatures;

/// <summary>
/// Records the refusal of the signer who holds a personal token; the request ends declined. Not transactional: an expired request
/// is stored as expired although the refusal is rejected.
/// </summary>
/// <param name="Id">The request.</param>
/// <param name="Token">The personal signing token of the signer.</param>
/// <param name="Reason">Why the signer declines.</param>
public sealed record DeclineContractSignatureRequestCommand(Guid Id, string? Token, string? Reason) : ICommand<ContractSignatureRequestDto>;
