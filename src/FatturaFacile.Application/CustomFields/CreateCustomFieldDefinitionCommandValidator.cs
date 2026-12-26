// <copyright file="CreateCustomFieldDefinitionCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CustomFields;

/// <summary>Validates <see cref="CreateCustomFieldDefinitionCommand"/>.</summary>
/// <param name="texts">The texts.</param>
public sealed class CreateCustomFieldDefinitionCommandValidator(CustomFieldTexts texts)
    : CustomFieldDefinitionValidator<CreateCustomFieldDefinitionCommand>(texts, c => c.Input, creating: true);
