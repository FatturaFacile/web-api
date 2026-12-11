// <copyright file="GetContractSignatureRequestQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ContractAuthoring.Common;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ContractAuthoring.Signatures;

/// <summary>
/// Shows an e-signature request with its signers and its audit trail.
/// </summary>
/// <param name="Id">The request.</param>
public sealed record GetContractSignatureRequestQuery(Guid Id) : IQuery<ContractSignatureRequestDto>;
