// <copyright file="UpdateSlotCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AdventureParks.Slots;

/// <summary>
/// Validates the change of a slot: every field is optional.
/// </summary>
public sealed class UpdateSlotCommandValidator : SlotFieldsValidator<UpdateSlotCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="UpdateSlotCommandValidator"/> class.
    /// </summary>
    public UpdateSlotCommandValidator()
        : base(isCreate: false)
    {
    }
}
