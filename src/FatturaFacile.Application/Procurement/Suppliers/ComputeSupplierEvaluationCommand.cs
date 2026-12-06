// <copyright file="ComputeSupplierEvaluationCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Procurement.Common;

namespace FatturaFacile.Application.Procurement.Suppliers;

/// <summary>
/// Computes the evaluation of a supplier from its deliveries and orders and records it
/// ("POST /procurement/suppliers/{id}/evaluations/compute").
/// </summary>
/// <param name="SupplierId">The supplier.</param>
/// <param name="Input">The period and the comments of the request.</param>
public sealed record ComputeSupplierEvaluationCommand(Guid SupplierId, ProcurementPeriodInput Input) : ICommand<ComputedEvaluationDto>, ITransactionalRequest;
