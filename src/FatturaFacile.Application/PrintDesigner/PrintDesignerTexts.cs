// <copyright file="PrintDesignerTexts.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.PrintDesigner;

namespace FatturaFacile.Application.PrintDesigner;

/// <summary>The texts of the print designer in the language of the request.</summary>
/// <param name="translator">The translator.</param>
public sealed class PrintDesignerTexts(ITranslator translator)
{
    /// <summary>Translates a text.</summary>
    /// <param name="key">The qualified key.</param>
    /// <param name="fallback">The text when the dictionary has none.</param>
    /// <param name="parameters">The values of the placeholders.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The text.</returns>
    public async Task<string> TextAsync(string key, string fallback, IReadOnlyDictionary<string, object?>? parameters, CancellationToken cancellationToken) =>
        await translator.TranslateAsync(key, locale: null, parameters, cancellationToken).ConfigureAwait(false) ?? fallback;

    /// <summary>Gets the name of a template: the translated name of a system template, the stored name of the others.</summary>
    /// <param name="template">The template.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The name.</returns>
    public Task<string> NameAsync(PrintDocumentTemplate template, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(template);
        return template.SystemKey is null
            ? Task.FromResult(template.Name)
            : TextAsync($"printDesigner.systemTemplate.{template.SystemKey}.name", template.Name, parameters: null, cancellationToken);
    }

    /// <summary>Gets the description of a template: the translated one of a system template, the stored one of the others.</summary>
    /// <param name="template">The template.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The description.</returns>
    public Task<string?> DescriptionAsync(PrintDocumentTemplate template, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(template);
        return DescriptionCoreAsync(template, cancellationToken);
    }

    /// <summary>Translates a violation.</summary>
    /// <param name="violation">The violation.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The violation with its message.</returns>
    public Task<PrintViolationDto> ViolationAsync(PrintLayoutViolation violation, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(violation);
        return ViolationCoreAsync(violation, cancellationToken);
    }

    /// <summary>Translates a list of violations.</summary>
    /// <param name="violations">The violations.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The translated violations.</returns>
    public Task<IReadOnlyList<PrintViolationDto>> ViolationsAsync(IEnumerable<PrintLayoutViolation> violations, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(violations);
        return ViolationsCoreAsync(violations, cancellationToken);
    }

    private async Task<string?> DescriptionCoreAsync(PrintDocumentTemplate template, CancellationToken cancellationToken) =>
        template.SystemKey is null
            ? template.Description
            : await TextAsync($"printDesigner.systemTemplate.{template.SystemKey}.description", template.Description ?? string.Empty, parameters: null, cancellationToken).ConfigureAwait(false);

    private async Task<PrintViolationDto> ViolationCoreAsync(PrintLayoutViolation violation, CancellationToken cancellationToken)
    {
        var message = await TextAsync($"printDesigner.violation.{violation.Code}", violation.Code, violation.MessageValues(), cancellationToken).ConfigureAwait(false);
        return new PrintViolationDto
        {
            Code = violation.Code,
            Severity = violation.Severity,
            MessageKey = "PRINTD.VIOLATION." + violation.Code,
            Params = violation.Parameters,
            ElementId = violation.ElementId,
            Zone = violation.Zone,
            X = violation.X,
            Y = violation.Y,
            Width = violation.Width,
            Height = violation.Height,
            Bottom = violation.Bottom,
            Limit = violation.Limit,
            Message = message,
        };
    }

    private async Task<IReadOnlyList<PrintViolationDto>> ViolationsCoreAsync(IEnumerable<PrintLayoutViolation> violations, CancellationToken cancellationToken)
    {
        var result = new List<PrintViolationDto>();
        foreach (var violation in violations)
        {
            result.Add(await ViolationCoreAsync(violation, cancellationToken).ConfigureAwait(false));
        }

        return result;
    }
}
