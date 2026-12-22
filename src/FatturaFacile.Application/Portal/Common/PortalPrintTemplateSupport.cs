// <copyright file="PortalPrintTemplateSupport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.PrintDesigner;
using FatturaFacile.Domain.PrintDesigner;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Portal.Common;

/// <summary>
/// Shared helpers for resolving print templates and sanitizing download filenames in the customer portal.
/// </summary>
internal static class PortalPrintTemplateSupport
{
    /// <summary>Sanitizes a file name to safe ASCII characters.</summary>
    /// <param name="raw">The raw file name.</param>
    /// <returns>The sanitized file name.</returns>
    public static string SanitizeFileName(string raw)
    {
        var chars = raw.Select(c => char.IsAsciiLetterOrDigit(c) || c is '.' or '-' or '_' ? c : '-').ToArray();
        return new string(chars);
    }

    /// <summary>Resolves the active print template draft for a document type, falling back to a built-in system template.</summary>
    /// <param name="templates">The print template repository.</param>
    /// <param name="loader">The print template loader.</param>
    /// <param name="documentType">The document type.</param>
    /// <param name="systemFallback">Factory for the built-in system template.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The resolved template draft.</returns>
    public static async Task<PrintTemplateDraft> ResolveDraftAsync(
        IRepository<PrintDocumentTemplate> templates,
        PrintTemplateLoader loader,
        string documentType,
        Func<PrintSystemTemplateDefinition> systemFallback,
        CancellationToken cancellationToken)
    {
        var candidates = await templates.ListAsync(t => t.DocumentType == documentType && t.IsActive, cancellationToken).ConfigureAwait(false);
        var selected = candidates.FirstOrDefault(t => t.IsDefaultForTenant) ?? candidates.FirstOrDefault();
        if (selected is not null)
        {
            var state = await loader.StateAsync(selected, cancellationToken).ConfigureAwait(false);
            return PrintTemplateDraft.FromTemplate(state);
        }

        var system = systemFallback();
        using var doc = JsonDocument.Parse(system.LayoutSchemaJson);
        return new PrintTemplateDraft(
            system.Key,
            Description: null,
            system.DocumentType,
            system.PageSize,
            system.CustomWidthMm,
            system.CustomHeightMm,
            system.Orientation,
            LetterheadProfileId: null,
            doc.RootElement.Clone(),
            Css: null,
            IsDefault: true,
            IsActive: true,
            ChangeSummary: null,
            [.. system.Zones]);
    }
}
