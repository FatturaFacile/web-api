// <copyright file="CustomPrintTemplateErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.CustomFields.Printing;

/// <summary>The "not found" errors of the print templates.</summary>
public static class CustomPrintTemplateErrors
{
    /// <summary>The template does not exist, is not visible or cannot be used for this document.</summary>
    /// <returns>The error.</returns>
    public static EntityNotFoundException TemplateNotFound() =>
        new("custom_print_template_not_found", "The print template does not exist.", parameters: null);

    /// <summary>The document does not exist in this company.</summary>
    /// <returns>The error.</returns>
    public static EntityNotFoundException DocumentNotFound() =>
        new("custom_print_document_not_found", "The document does not exist.", parameters: null);
}
