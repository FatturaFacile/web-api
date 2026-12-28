// <copyright file="CustomFieldErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.CustomFields;

/// <summary>The missing resources of the custom fields module.</summary>
public static class CustomFieldErrors
{
    /// <summary>The definition does not exist in the company.</summary>
    /// <returns>The exception (404).</returns>
    public static EntityNotFoundException DefinitionNotFound() =>
        new("custom_field_definition_not_found", "The custom field does not exist.", parameters: null);

    /// <summary>The entity does not carry custom fields.</summary>
    /// <returns>The exception (404).</returns>
    public static EntityNotFoundException EntityNotFound() =>
        new("custom_field_entity_not_found", "This entity has no custom fields.", parameters: null);

    /// <summary>The reference target does not exist.</summary>
    /// <returns>The exception (404).</returns>
    public static EntityNotFoundException ReferenceTargetNotFound() =>
        new("custom_field_reference_target_not_found", "This reference target does not exist.", parameters: null);
}
