// <copyright file="DmsFolderErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>The business errors of the folders of the document manager.</summary>
public static class DmsFolderErrors
{
    /// <summary>The folder does not exist.</summary>
    /// <returns>The exception to throw.</returns>
    public static EntityNotFoundException NotFound() =>
        new("dms_folder_not_found", "Folder not found.", parameters: null);

    /// <summary>A sibling folder already has the name.</summary>
    /// <returns>The exception to throw.</returns>
    public static FieldRuleViolationException NameTaken() =>
        new("dms_folder_name_taken", "name", "A folder with this name already exists here.");

    /// <summary>The parent does not exist, or is the folder itself or a folder under it.</summary>
    /// <returns>The exception to throw.</returns>
    public static FieldRuleViolationException ParentInvalid() =>
        new("dms_folder_parent_invalid", "parent_id", "The selected parent folder is invalid.");

    /// <summary>The folder still holds folders or documents.</summary>
    /// <returns>The exception to throw.</returns>
    public static FieldRuleViolationException NotEmpty() =>
        new("dms_folder_not_empty", "id", "The folder still contains folders or documents.");
}
