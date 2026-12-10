// <copyright file="UpdateClmClauseTemplateCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Clm.ClauseTemplates;

/// <summary>
/// Validates <see cref="UpdateClmClauseTemplateCommand"/>.
/// </summary>
public sealed class UpdateClmClauseTemplateCommandValidator : ClmClauseTemplateFieldsValidator<UpdateClmClauseTemplateCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="UpdateClmClauseTemplateCommandValidator"/> class.
    /// </summary>
    public UpdateClmClauseTemplateCommandValidator()
        : base(isCreate: false)
    {
    }
}
