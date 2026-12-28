// <copyright file="CalculateQrContentQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Tools.QrGenerator;

/// <summary>Validates <see cref="CalculateQrContentQuery"/>: the kind and the lengths; the content is checked when it is built.</summary>
public sealed class CalculateQrContentQueryValidator : AbstractValidator<CalculateQrContentQuery>
{
    private static readonly string[] Securities = ["WPA", "WEP", "nopass"];

    /// <summary>Initializes a new instance of the <see cref="CalculateQrContentQueryValidator"/> class.</summary>
    public CalculateQrContentQueryValidator()
    {
        _ = RuleFor(q => q.Input.Kind)
            .Must(kind => kind is not null && QrContentKinds.All.Contains(kind, StringComparer.Ordinal))
            .WithMessage("The kind of content is unknown.")
            .OverridePropertyName("kind");
        _ = RuleFor(q => q.Input.Security)
            .Must(s => s is null || Securities.Contains(s, StringComparer.Ordinal))
            .WithMessage("The protection of the network is unknown.")
            .OverridePropertyName("security");
        _ = RuleFor(q => q.Input.WebAddress).MaximumLength(2000).OverridePropertyName("web_address");
        _ = RuleFor(q => q.Input.Text).MaximumLength(3000).OverridePropertyName("text");
        _ = RuleFor(q => q.Input.Ssid).MaximumLength(64).OverridePropertyName("ssid");
        _ = RuleFor(q => q.Input.Password).MaximumLength(128).OverridePropertyName("password");
        _ = RuleFor(q => q.Input.Recipient).MaximumLength(254).OverridePropertyName("recipient");
        _ = RuleFor(q => q.Input.Subject).MaximumLength(200).OverridePropertyName("subject");
        _ = RuleFor(q => q.Input.Phone).MaximumLength(40).OverridePropertyName("phone");
        _ = RuleFor(q => q.Input.Name).MaximumLength(70).OverridePropertyName("name");
        _ = RuleFor(q => q.Input.Iban).MaximumLength(42).OverridePropertyName("iban");
        _ = RuleFor(q => q.Input.Bic).MaximumLength(11).OverridePropertyName("bic");
        _ = RuleFor(q => q.Input.Remittance).MaximumLength(140).OverridePropertyName("remittance");
    }
}
