// <copyright file="UpdateClmObligationCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Clm.Obligations;

/// <summary>
/// Validates <see cref="UpdateClmObligationCommand"/>.
/// </summary>
public sealed class UpdateClmObligationCommandValidator : ClmObligationFieldsValidator<UpdateClmObligationCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="UpdateClmObligationCommandValidator"/> class.
    /// </summary>
    public UpdateClmObligationCommandValidator()
        : base(isCreate: false)
    {
    }
}
