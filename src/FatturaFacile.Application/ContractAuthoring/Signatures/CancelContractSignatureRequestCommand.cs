// <copyright file="CancelContractSignatureRequestCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ContractAuthoring.Common;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ContractAuthoring.Signatures;

/// <summary>
/// Cancels a draft or sent signature request; a closed request cannot be cancelled.
/// </summary>
/// <param name="Id">The request.</param>
public sealed record CancelContractSignatureRequestCommand(Guid Id) : ICommand<ContractSignatureRequestDto>, ITransactionalRequest;
