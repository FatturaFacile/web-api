// <copyright file="ListRegisterContractHistoryQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ContractRegister.Common;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ContractRegister.Contracts;

/// <summary>
/// Lists every status change of a contract, newest first.
/// </summary>
/// <param name="Kind">The kind of contract: customer or supplier.</param>
/// <param name="ContractId">The contract.</param>
public sealed record ListRegisterContractHistoryQuery(string Kind, Guid ContractId) : IQuery<IReadOnlyList<ContractStatusChangeDto>>;
