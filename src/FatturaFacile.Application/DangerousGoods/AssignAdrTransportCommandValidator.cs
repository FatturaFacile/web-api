// <copyright file="AssignAdrTransportCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.DangerousGoods;

/// <summary>Validates an assignment; the driver and vehicle are both optional, an empty value clears them.</summary>
public sealed class AssignAdrTransportCommandValidator : AbstractValidator<AssignAdrTransportCommand>
{
    /// <summary>Initializes a new instance of the <see cref="AssignAdrTransportCommandValidator"/> class.</summary>
    public AssignAdrTransportCommandValidator()
    {
        _ = RuleFor(c => c.DeliveryNoteId).NotEmpty().OverridePropertyName("delivery_note_id");
    }
}
