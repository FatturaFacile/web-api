// <copyright file="CreateContractCallOffCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Procurement.SupplierContracts;

/// <summary>
/// Places a call-off order on a framework agreement ("POST /procurement/contracts/{id}/call-offs").
/// </summary>
/// <param name="ContractId">The agreement.</param>
/// <param name="Input">The call-off fields.</param>
public sealed record CreateContractCallOffCommand(Guid ContractId, ContractCallOffInput Input) : ICommand<CallOffOrderDto>, ITransactionalRequest;
