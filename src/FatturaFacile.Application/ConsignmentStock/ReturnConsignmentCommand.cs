// <copyright file="ReturnConsignmentCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ConsignmentStock;

/// <summary>
/// Gives goods back with a return delivery note.
/// </summary>
/// <param name="AgreementId">The agreement.</param>
/// <param name="DestinationWarehouseId">Our warehouse receiving the goods (outbound).</param>
/// <param name="Notes">The notes.</param>
/// <param name="Lines">The lines.</param>
public sealed record ReturnConsignmentCommand(
    Guid AgreementId,
    Guid? DestinationWarehouseId,
    string? Notes,
    IReadOnlyList<ReturnLineInput> Lines)
    : ICommand<ConsignmentMovementResultDto>, ITransactionalRequest;
