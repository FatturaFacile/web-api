// <copyright file="AddSupplierContractLineCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Procurement.SupplierContracts;

/// <summary>
/// Adds an item to a framework agreement ("POST /procurement/contracts/{id}/lines").
/// </summary>
/// <param name="ContractId">The agreement.</param>
/// <param name="Input">The line fields.</param>
public sealed record AddSupplierContractLineCommand(Guid ContractId, SupplierContractLineInput Input) : ICommand<SupplierContractLineDto>, ITransactionalRequest;
