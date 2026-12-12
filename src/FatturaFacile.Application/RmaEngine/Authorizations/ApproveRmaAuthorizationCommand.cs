// <copyright file="ApproveRmaAuthorizationCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.RmaEngine.Authorizations;

/// <summary>
/// Approves a return, or refuses it with a reason, and books the prepaid return label ("POST /api/v1/rma-engine/rmas/{id}/approve",
/// Laravel "ApproveRmaAndGenerateReturnLabelCommand").
/// </summary>
public sealed record ApproveRmaAuthorizationCommand : ICommand<RmaAuthorizationDto>, ITransactionalRequest
{
    /// <summary>Gets the return.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the approved quantity of the lines; every line is approved in full when none is sent.</summary>
    public Optional<IReadOnlyList<RmaApprovalLineInput>?> Lines { get; init; }

    /// <summary>Gets the carrier of the label.</summary>
    public Optional<string?> CarrierCode { get; init; }

    /// <summary>Gets a value indicating whether the label is booked now (default yes).</summary>
    public Optional<bool?> GenerateLabel { get; init; }

    /// <summary>Gets the warehouse that receives the goods.</summary>
    public Optional<Guid?> WarehouseId { get; init; }

    /// <summary>Gets the reason to refuse the return instead of approving it.</summary>
    public Optional<string?> RejectionReason { get; init; }
}
