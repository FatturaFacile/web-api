// <copyright file="UpdateCustomFieldDefinitionCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CustomFields;

/// <summary>Validates <see cref="UpdateCustomFieldDefinitionCommand"/>.</summary>
/// <param name="texts">The texts.</param>
public sealed class UpdateCustomFieldDefinitionCommandValidator(CustomFieldTexts texts)
    : CustomFieldDefinitionValidator<UpdateCustomFieldDefinitionCommand>(texts, c => c.Input, creating: false);
