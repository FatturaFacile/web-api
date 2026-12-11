// <copyright file="ListContractSignatureRequestsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ContractAuthoring.Common;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ContractAuthoring.Signatures;

/// <summary>
/// Lists the e-signature requests of a contract with their signers, the latest first.
/// </summary>
/// <param name="Kind">The kind of contract: customer or supplier.</param>
/// <param name="ContractId">The contract.</param>
public sealed record ListContractSignatureRequestsQuery(string Kind, Guid ContractId) : IQuery<IReadOnlyList<ContractSignatureRequestDto>>;
