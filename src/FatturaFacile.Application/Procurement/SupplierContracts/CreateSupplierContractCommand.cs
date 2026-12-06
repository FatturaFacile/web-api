// <copyright file="CreateSupplierContractCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Procurement.SupplierContracts;

/// <summary>
/// Registers a supplier contract ("POST /procurement/contracts").
/// </summary>
/// <param name="Input">The contract fields.</param>
public sealed record CreateSupplierContractCommand(SupplierContractInput Input) : ICommand<SupplierContractDto>, ITransactionalRequest;
