// <copyright file="OmniTemplateValidator{T}.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.RegularExpressions;
using FatturaFacile.Domain.OmnichannelMessaging;
using FatturaFacile.Domain.ValueObjects;
using FluentValidation;

namespace FatturaFacile.Application.OmnichannelMessaging;

/// <summary>The member rules shared by the template validators.</summary>
/// <typeparam name="T">The command.</typeparam>
public abstract partial class OmniTemplateValidator<T> : AbstractValidator<T>
{
    private const int MaxButtons = 3;
    private const int MaxPlaceholders = 20;

    /// <summary>Initializes a new instance of the <see cref="OmniTemplateValidator{T}"/> class. Members that are not sent pass.</summary>
    /// <param name="input">Reads the members.</param>
    protected OmniTemplateValidator(Func<T, OmniTemplateInput> input)
    {
        _ = RuleFor(c => input(c).TemplateCode).MaximumLength(80).Matches(Code).OverridePropertyName("template_code");
        _ = RuleFor(c => input(c).ExternalTemplateName).MaximumLength(120).Matches(ExternalName).OverridePropertyName("external_template_name");
        _ = RuleFor(c => input(c).Category).Must(v => IsOneOf(v, OmniMessageCategories.All)).OverridePropertyName("category").WithMessage("Unknown category.");
        _ = RuleFor(c => input(c).LocaleCode).Must(v => IsOneOf(v, [.. LocaleCode.Supported.Select(l => l.Value)])).OverridePropertyName("locale_code").WithMessage("Unsupported language.");
        _ = RuleFor(c => input(c).HeaderMediaType).Must(v => IsOneOf(v, OmniHeaderMediaTypes.All)).OverridePropertyName("header_media_type").WithMessage("Unknown header type.");
        _ = RuleFor(c => input(c).ApprovalStatus).Must(v => IsOneOf(v, OmniApprovalStatuses.All)).OverridePropertyName("approval_status").WithMessage("Unknown approval status.");
        _ = RuleFor(c => input(c).BodyText).Length(1, 1024).OverridePropertyName("body_text");
        _ = RuleFor(c => input(c).BodyText)
            .Must(b => b is null || OmniTemplateText.IsSequential(b))
            .OverridePropertyName("body_text")
            .WithMessage("Placeholders must run {{1}}, {{2}}, {{3}} without gaps.");
        _ = RuleFor(c => input(c).BodyPlaceholdersSchema)
            .Must(s => s is null || (s.Count <= MaxPlaceholders && s.All(IsValidPlaceholder)))
            .OverridePropertyName("body_placeholders_schema")
            .WithMessage("The placeholder schema is not valid.");
        _ = RuleFor(c => input(c).InteractiveButtons)
            .Must(b => b is null || (b.Count <= MaxButtons && b.All(IsValidButton)))
            .OverridePropertyName("interactive_buttons")
            .WithMessage("The buttons are not valid.");
    }

    [GeneratedRegex("^[a-z0-9][a-z0-9_]*$", RegexOptions.None, matchTimeoutMilliseconds: 1000)]
    private static partial Regex Code { get; }

    [GeneratedRegex("^[a-z0-9_]+$", RegexOptions.None, matchTimeoutMilliseconds: 1000)]
    private static partial Regex ExternalName { get; }

    [GeneratedRegex("^[A-Za-z0-9_]+$", RegexOptions.None, matchTimeoutMilliseconds: 1000)]
    private static partial Regex ButtonId { get; }

    private static bool IsOneOf(string? value, IReadOnlyList<string> allowed) => value is null || allowed.Contains(value, StringComparer.Ordinal);

    private static bool IsValidPlaceholder(OmniPlaceholder? item) =>
        item is { Index: >= 1 and <= MaxPlaceholders, Key.Length: > 0 and <= 60 } && (item.Label?.Length ?? 0) <= 120 && (item.Source?.Length ?? 0) <= 120;

    private static bool IsValidButton(OmniButton? button) =>
        button is { Id.Length: > 0 and <= 64, Label.Length: > 0 and <= 25 } && ButtonId.IsMatch(button.Id) && IsType(button.Type) && IsAddress(button.Url);

    private static bool IsType(string? type) => string.Equals(type, "quick_reply", StringComparison.Ordinal) || string.Equals(type, "url", StringComparison.Ordinal);

    private static bool IsWebAddress(string address) =>
        Uri.TryCreate(address, UriKind.Absolute, out var url)
        && (string.Equals(url.Scheme, Uri.UriSchemeHttps, StringComparison.Ordinal) || string.Equals(url.Scheme, Uri.UriSchemeHttp, StringComparison.Ordinal));

    private static bool IsAddress(string? address) =>
        string.IsNullOrEmpty(address) || (address.Length <= 500 && IsWebAddress(address));
}
