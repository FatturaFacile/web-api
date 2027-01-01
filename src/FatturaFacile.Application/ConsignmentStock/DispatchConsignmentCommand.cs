// <copyright file="DispatchConsignmentCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ConsignmentStock;

/// <summary>
/// Sends goods to the warehouse of the partner.
/// </summary>
/// <param name="AgreementId">The agreement.</param>
/// <param name="Dispatch">The dispatch.</param>
public sealed record DispatchConsignmentCommand(
    Guid AgreementId,
    ConsignmentDispatchInput Dispatch)
    : ICommand<ConsignmentMovementResultDto>, ITransactionalRequest;
