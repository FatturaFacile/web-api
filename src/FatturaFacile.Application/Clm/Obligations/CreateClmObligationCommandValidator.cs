// <copyright file="CreateClmObligationCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Clm.Obligations;

/// <summary>
/// Validates <see cref="CreateClmObligationCommand"/>.
/// </summary>
public sealed class CreateClmObligationCommandValidator : ClmObligationFieldsValidator<CreateClmObligationCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="CreateClmObligationCommandValidator"/> class.
    /// </summary>
    public CreateClmObligationCommandValidator()
        : base(isCreate: true)
    {
    }
}
