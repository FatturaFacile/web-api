// <copyright file="ReplyMessageCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.RegularExpressions;
using FluentValidation;

namespace FatturaFacile.Application.CertifiedMail;

/// <summary>Validates <see cref="ReplyMessageCommand"/>.</summary>
public sealed partial class ReplyMessageCommandValidator : AbstractValidator<ReplyMessageCommand>
{
    private const int MaxAttachmentBytes = 20480 * 1024;

    /// <summary>Initializes a new instance of the <see cref="ReplyMessageCommandValidator"/> class.</summary>
    public ReplyMessageCommandValidator()
    {
        _ = RuleFor(c => c.Subject).NotEmpty().MaximumLength(255).OverridePropertyName("subject");
        _ = RuleFor(c => c.Body).NotEmpty().MaximumLength(50000).OverridePropertyName("body");
        _ = RuleFor(c => c.ToAddresses.Count).LessThanOrEqualTo(20).OverridePropertyName("to_addresses");
        _ = RuleForEach(c => c.ToAddresses)
            .Must(a => a.Length <= 190 && Address.IsMatch(a))
            .WithMessage("The recipient must be a valid email address.").OverridePropertyName("to_addresses");
        _ = RuleFor(c => c.Attachments.Count).LessThanOrEqualTo(10).OverridePropertyName("attachments");
        _ = RuleForEach(c => c.Attachments)
            .Must(f => f.Content.Length <= MaxAttachmentBytes)
            .WithMessage("An attachment may not be greater than 20480 kilobytes.").OverridePropertyName("attachments");
    }

    /// <summary>Gets the pattern of an address that is safe in an SMTP command.</summary>
    [GeneratedRegex("^[^@\\s<>,;\"]+@[^@\\s<>,;\"]+$", RegexOptions.None, 1000)]
    internal static partial Regex Address { get; }
}
