// <copyright file="CreateSlotCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AdventureParks.Slots;

/// <summary>
/// Validates a new slot: the times are required.
/// </summary>
public sealed class CreateSlotCommandValidator : SlotFieldsValidator<CreateSlotCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="CreateSlotCommandValidator"/> class.
    /// </summary>
    public CreateSlotCommandValidator()
        : base(isCreate: true)
    {
    }
}
