// <copyright file="GetRequisitionQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Buying.Requisitions;

/// <summary>
/// Gets a requisition with its lines, history, document links and approval steps.
/// </summary>
/// <param name="Id">The requisition.</param>
public sealed record GetRequisitionQuery(Guid Id) : IQuery<RequisitionDto>;
