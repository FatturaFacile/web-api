// <copyright file="CreateClmClauseTemplateCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Clm.ClauseTemplates;

/// <summary>
/// Validates <see cref="CreateClmClauseTemplateCommand"/>.
/// </summary>
public sealed class CreateClmClauseTemplateCommandValidator : ClmClauseTemplateFieldsValidator<CreateClmClauseTemplateCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="CreateClmClauseTemplateCommandValidator"/> class.
    /// </summary>
    public CreateClmClauseTemplateCommandValidator()
        : base(isCreate: true)
    {
    }
}
