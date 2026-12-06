// <copyright file="RecordSupplierEvaluationCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Procurement.Suppliers;

/// <summary>
/// Records a formal evaluation of a supplier ("POST /procurement/suppliers/{id}/evaluations").
/// </summary>
/// <param name="SupplierId">The supplier.</param>
/// <param name="Input">The body of the request.</param>
public sealed record RecordSupplierEvaluationCommand(Guid SupplierId, SupplierEvaluationInput Input) : ICommand<SupplierEvaluationDto>, ITransactionalRequest;
