// <copyright file="CreatePpeCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AdventureParks;

namespace FatturaFacile.Application.AdventureParks.Ppe;

/// <summary>
/// Validates a new item.
/// </summary>
public sealed class CreatePpeCommandValidator : PpeFieldsValidator<CreatePpeCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="CreatePpeCommandValidator"/> class.
    /// </summary>
    public CreatePpeCommandValidator()
    {
        RequiredText(c => c.SerialCode, "serial_code", PpeAsset.SerialCodeMaxLength, _ => true);
        RequireIdentity(isCreate: true);
    }
}
