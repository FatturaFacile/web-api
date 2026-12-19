// <copyright file="DmsTagErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>The business errors of the tags of the document manager.</summary>
public static class DmsTagErrors
{
    /// <summary>The tag does not exist.</summary>
    /// <returns>The exception to throw.</returns>
    public static EntityNotFoundException NotFound() =>
        new("dms_tag_not_found", "Tag not found.", parameters: null);

    /// <summary>The company already has a tag with the name.</summary>
    /// <returns>The exception to throw.</returns>
    public static FieldRuleViolationException NameTaken() =>
        new("dms_tag_name_taken", "name", "The name has already been taken.");

    /// <summary>A tag of a request does not exist in the company.</summary>
    /// <param name="index">The position of the tag in the list.</param>
    /// <returns>The exception to throw.</returns>
    public static FieldRuleViolationException Invalid(int index) =>
        new("dms_tag_invalid", $"tag_ids.{index.ToString(CultureInfo.InvariantCulture)}", "The selected tag is invalid.");
}
