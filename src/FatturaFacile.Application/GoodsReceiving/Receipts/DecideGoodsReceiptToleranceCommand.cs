// <copyright file="DecideGoodsReceiptToleranceCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.GoodsReceiving.Receipts;

/// <summary>
/// The buyer decision on an out-of-tolerance delivery (Laravel "GoodsReceiptService::approveTolerance" and "rejectTolerance"):
/// an authorisation lets the receiver post, a refusal sends the receipt back to the receiver to correct the quantities.
/// </summary>
public sealed record DecideGoodsReceiptToleranceCommand : ICommand<GoodsReceiptDto>
{
    /// <summary>The shortest notes accepted.</summary>
    public const int NotesMinLength = 3;

    /// <summary>Gets the receipt.</summary>
    public required Guid Id { get; init; }

    /// <summary>Gets a value indicating whether the delivery is authorised (otherwise it is refused).</summary>
    public required bool Approve { get; init; }

    /// <summary>Gets the notes of the decision, 3 to 2000 characters.</summary>
    public Optional<string?> Notes { get; init; }
}
