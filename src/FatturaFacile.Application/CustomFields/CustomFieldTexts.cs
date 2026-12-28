// <copyright file="CustomFieldTexts.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;

namespace FatturaFacile.Application.CustomFields;

/// <summary>The seeded texts of the CUSTOM_FIELDS group in the language of the request.</summary>
/// <param name="translator">The translator.</param>
public sealed class CustomFieldTexts(ITranslator translator)
{
    private const string Group = "CUSTOM_FIELDS.";

    /// <summary>Builds the message of a generic validation rule about a custom field.</summary>
    /// <param name="rule">The key under VAL.</param>
    /// <param name="label">The label of the field.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The message.</returns>
    public Task<string> RuleAsync(string rule, string label, CancellationToken cancellationToken) =>
        TextAsync("VAL." + rule, new Dictionary<string, object?>(StringComparer.Ordinal) { ["attribute"] = label }, cancellationToken);

    /// <summary>
    /// Gets a label.
    /// </summary>
    /// <param name="key">The key under CUSTOM_FIELDS.LBL.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The text.</returns>
    public Task<string> LabelAsync(string key, CancellationToken cancellationToken) => TextAsync("LBL." + key, parameters: null, cancellationToken);

    /// <summary>Gets an API message.</summary>
    /// <param name="key">The key under MSG.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The message, or the key.</returns>
    public Task<string> MessageAsync(string key, CancellationToken cancellationToken) => TextAsync("MSG." + key, parameters: null, cancellationToken);

    /// <summary>Gets a validation message.</summary>
    /// <param name="rule">The key under VAL.</param>
    /// <param name="field">The path of the field; its last segment names the field.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The message.</returns>
    public Task<string> ValidationAsync(string rule, string field, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(field);
        return ValidationCoreAsync(rule, field, cancellationToken);
    }

    /// <summary>Gets the message of a broken rule.</summary>
    /// <param name="problem">The problem.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The message.</returns>
    public Task<string> ErrorAsync(CustomFieldProblem problem, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(problem);
        return ErrorCoreAsync(problem, cancellationToken);
    }

    /// <summary>Builds the 422 answer of broken rules.</summary>
    /// <param name="problems">The problems.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The exception to throw.</returns>
    public Task<RequestValidationException> RejectionAsync(IReadOnlyList<CustomFieldProblem> problems, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(problems);
        return RejectionCoreAsync(problems, cancellationToken);
    }

    private async Task<string> ValidationCoreAsync(string rule, string field, CancellationToken cancellationToken)
    {
        // An item of a list ("columns.0") is named after its list.
        var name = field.Split('.').Last(part => !int.TryParse(part, NumberStyles.None, CultureInfo.InvariantCulture, out _));
        var label = await TextAsync("FIELD." + name, parameters: null, cancellationToken).ConfigureAwait(false);
        var parameters = new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["attribute"] = string.Equals(label, Group + "FIELD." + name, StringComparison.Ordinal) ? name : label,
        };
        return await TextAsync("VAL." + rule, parameters, cancellationToken).ConfigureAwait(false);
    }

    private async Task<string> ErrorCoreAsync(CustomFieldProblem problem, CancellationToken cancellationToken)
    {
        var text = await TextAsync("ERR." + problem.Code, parameters: null, cancellationToken).ConfigureAwait(false);
        return problem.Name is null
            ? text
            : text.Replace("{name}", problem.Name, StringComparison.Ordinal).Replace("{key}", problem.Name, StringComparison.Ordinal)
                .Replace("{type}", problem.Name, StringComparison.Ordinal);
    }

    private async Task<RequestValidationException> RejectionCoreAsync(IReadOnlyList<CustomFieldProblem> problems, CancellationToken cancellationToken)
    {
        var errors = new Dictionary<string, IReadOnlyList<string>>(StringComparer.Ordinal);
        foreach (var group in problems.GroupBy(p => p.Field, StringComparer.Ordinal))
        {
            var messages = new List<string>();
            foreach (var problem in group)
            {
                messages.Add(await ErrorCoreAsync(problem, cancellationToken).ConfigureAwait(false));
            }

            errors[group.Key] = messages;
        }

        return new RequestValidationException(errors);
    }

    private async Task<string> TextAsync(string key, IReadOnlyDictionary<string, object?>? parameters, CancellationToken cancellationToken) =>
        await translator.TranslateAsync(Group + key, locale: null, parameters, cancellationToken).ConfigureAwait(false) ?? (Group + key);
}
