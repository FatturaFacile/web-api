// <copyright file="ApprovePortalMovementRequestCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Domain.Inventory;
using FluentValidation;

namespace FatturaFacile.Application.Inventory.Portal;

/// <summary>
/// Validates <see cref="ApprovePortalMovementRequestCommand"/>.
/// </summary>
public sealed class ApprovePortalMovementRequestCommandValidator : AbstractValidator<ApprovePortalMovementRequestCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ApprovePortalMovementRequestCommandValidator"/> class.
    /// </summary>
    public ApprovePortalMovementRequestCommandValidator()
    {
        this.MaxLength(c => c.DecisionNote.Value, "decision_note", PortalMovementRequest.DecisionNoteMaxLength);
    }
}
