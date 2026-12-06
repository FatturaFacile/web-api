// <copyright file="UpdateSupplierContractCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Procurement.SupplierContracts;

/// <summary>
/// Validates the update of a supplier contract.
/// </summary>
/// <param name="suppliers">The suppliers.</param>
/// <param name="contracts">The contracts.</param>
public sealed class UpdateSupplierContractCommandValidator(IRepository<Supplier> suppliers, IRepository<SupplierContract> contracts)
    : SupplierContractValidator<UpdateSupplierContractCommand>(c => c.Input, c => c.Id, suppliers, contracts, creating: false);
