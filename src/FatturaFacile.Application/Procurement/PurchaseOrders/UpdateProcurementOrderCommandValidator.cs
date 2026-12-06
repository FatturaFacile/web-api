// <copyright file="UpdateProcurementOrderCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Buying.Requisitions;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Procurement.PurchaseOrders;

/// <summary>
/// Validates the changes to a draft purchase order (Laravel "UpdatePurchaseOrderRequest").
/// </summary>
/// <param name="suppliers">The suppliers of the tenant.</param>
/// <param name="contracts">The agreements of the tenant.</param>
/// <param name="requisitions">The requisitions of the tenant.</param>
public sealed class UpdateProcurementOrderCommandValidator(IRepository<Supplier> suppliers, IRepository<SupplierContract> contracts, IRepository<PurchaseRequisition> requisitions)
    : PurchaseOrderValidator<UpdateProcurementOrderCommand>(c => c.Input, suppliers, contracts, requisitions, creating: false);
