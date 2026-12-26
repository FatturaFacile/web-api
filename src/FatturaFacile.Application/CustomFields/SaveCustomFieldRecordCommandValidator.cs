// <copyright file="SaveCustomFieldRecordCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CustomFields;

/// <summary>Requires the values object.</summary>
public sealed class SaveCustomFieldRecordCommandValidator : CustomFieldValidator<SaveCustomFieldRecordCommand>
{
    /// <summary>Initializes a new instance of the <see cref="SaveCustomFieldRecordCommandValidator"/> class.</summary>
    /// <param name="texts">The texts.</param>
    public SaveCustomFieldRecordCommandValidator(CustomFieldTexts texts)
        : base(texts)
    {
        Check("custom_fields", c => c.CustomFields is { Count: > 0 } ? null : "required");
    }
}
