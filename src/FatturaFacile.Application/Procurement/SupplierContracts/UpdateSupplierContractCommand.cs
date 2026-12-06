// <copyright file="UpdateSupplierContractCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Procurement.SupplierContracts;

/// <summary>
/// Changes the fields that were sent of a supplier contract that is not locked ("PUT|PATCH /procurement/contracts/{contract}").
/// </summary>
/// <param name="Id">The contract.</param>
/// <param name="Input">The fields to change.</param>
public sealed record UpdateSupplierContractCommand(Guid Id, SupplierContractInput Input) : ICommand<SupplierContractDto>, ITransactionalRequest;
