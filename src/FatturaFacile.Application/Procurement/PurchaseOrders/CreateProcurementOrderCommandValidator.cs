// <copyright file="CreateProcurementOrderCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Buying.Requisitions;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Procurement.PurchaseOrders;

/// <summary>
/// Validates a new purchase order (Laravel "StorePurchaseOrderRequest").
/// </summary>
/// <param name="suppliers">The suppliers of the tenant.</param>
/// <param name="contracts">The agreements of the tenant.</param>
/// <param name="requisitions">The requisitions of the tenant.</param>
public sealed class CreateProcurementOrderCommandValidator(IRepository<Supplier> suppliers, IRepository<SupplierContract> contracts, IRepository<PurchaseRequisition> requisitions)
    : PurchaseOrderValidator<CreateProcurementOrderCommand>(c => c.Input, suppliers, contracts, requisitions, creating: true);
