// <copyright file="PrintDesignerErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.PrintDesigner;

/// <summary>The business errors of the print designer module.</summary>
public static class PrintDesignerErrors
{
    /// <summary>Creates the error of a template that does not exist or belongs to another company.</summary>
    /// <returns>The error.</returns>
    public static EntityNotFoundException TemplateNotFound() => new("print_template_not_found", "The print template was not found.", parameters: null);

    /// <summary>Creates the error of a letterhead profile that does not exist or belongs to another company.</summary>
    /// <returns>The error.</returns>
    public static EntityNotFoundException LetterheadNotFound() => new("letterhead_not_found", "The letterhead profile does not exist.", parameters: null);

    /// <summary>Creates the error of a version that the template does not have.</summary>
    /// <returns>The error.</returns>
    public static EntityNotFoundException VersionNotFound() => new("print_template_version_not_found", "The version of the print template was not found.", parameters: null);

    /// <summary>Creates the error of a document picked for a preview that does not exist or belongs to another company.</summary>
    /// <returns>The error.</returns>
    public static EntityNotFoundException DocumentNotFound() => new("print_document_not_found", "The document picked for the preview was not found.", parameters: null);

    /// <summary>Creates the error of a write to a system template.</summary>
    /// <returns>The error.</returns>
    public static ForbiddenAccessException SystemTemplateReadOnly() => new("system_template_read_only", "System templates are read-only: copy the template to change it.");
}
