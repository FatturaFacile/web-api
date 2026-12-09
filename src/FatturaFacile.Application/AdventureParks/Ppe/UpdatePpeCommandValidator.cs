// <copyright file="UpdatePpeCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AdventureParks;

namespace FatturaFacile.Application.AdventureParks.Ppe;

/// <summary>
/// Validates the change of an item.
/// </summary>
public sealed class UpdatePpeCommandValidator : PpeFieldsValidator<UpdatePpeCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="UpdatePpeCommandValidator"/> class.
    /// </summary>
    public UpdatePpeCommandValidator()
    {
        RequiredText(c => c.SerialCode, "serial_code", PpeAsset.SerialCodeMaxLength, c => c.SerialCode.HasValue);
        RequireIdentity(isCreate: false);
    }
}
