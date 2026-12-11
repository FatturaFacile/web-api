// <copyright file="RejectPortalMovementRequestCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Domain.Inventory;
using FluentValidation;

namespace FatturaFacile.Application.Inventory.Portal;

/// <summary>
/// Validates <see cref="RejectPortalMovementRequestCommand"/>.
/// </summary>
public sealed class RejectPortalMovementRequestCommandValidator : AbstractValidator<RejectPortalMovementRequestCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="RejectPortalMovementRequestCommandValidator"/> class.
    /// </summary>
    public RejectPortalMovementRequestCommandValidator()
    {
        this.MaxLength(c => c.DecisionNote.Value, "decision_note", PortalMovementRequest.DecisionNoteMaxLength);
    }
}
