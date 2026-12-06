// <copyright file="CancelRequisitionCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Buying.Requisitions;

/// <summary>
/// Cancels a requisition that was not converted yet ("POST .../requisitions/{id}/cancel").
/// </summary>
/// <param name="Id">The requisition.</param>
public sealed record CancelRequisitionCommand(Guid Id) : ICommand<RequisitionDto>, ITransactionalRequest;
