// <copyright file="CreateSupplierContractCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Procurement.SupplierContracts;

/// <summary>
/// Validates the registration of a supplier contract.
/// </summary>
/// <param name="suppliers">The suppliers.</param>
/// <param name="contracts">The contracts.</param>
public sealed class CreateSupplierContractCommandValidator(IRepository<Supplier> suppliers, IRepository<SupplierContract> contracts)
    : SupplierContractValidator<CreateSupplierContractCommand>(c => c.Input, _ => null, suppliers, contracts, creating: true);
