// <copyright file="ReplenishConsignmentCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ConsignmentStock;

/// <summary>
/// Restocks: a new dispatch, or a purchase order for an inbound agreement.
/// </summary>
/// <param name="AgreementId">The agreement.</param>
/// <param name="OriginWarehouseId">Our warehouse (outbound).</param>
/// <param name="Lines">The lines.</param>
public sealed record ReplenishConsignmentCommand(
    Guid AgreementId,
    Guid? OriginWarehouseId,
    IReadOnlyList<DispatchLineInput> Lines)
    : ICommand<ConsignmentReplenishResultDto>, ITransactionalRequest;
