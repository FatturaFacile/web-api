// <copyright file="ReplyMagicLinkTicketCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Portal.Tickets;

/// <summary>
/// Validates <see cref="ReplyMagicLinkTicketCommand"/>.
/// </summary>
public sealed class ReplyMagicLinkTicketCommandValidator : AbstractValidator<ReplyMagicLinkTicketCommand>
{
    private const int MaxAttachments = 5;
    private const int MaxAttachmentBytes = 10 * 1024 * 1024;

    private static readonly string[] AllowedExtensions =
    [
        ".jpeg", ".png", ".jpg", ".pdf", ".webp", ".doc", ".docx",
    ];

    /// <summary>
    /// Initializes a new instance of the <see cref="ReplyMagicLinkTicketCommandValidator"/> class.
    /// </summary>
    public ReplyMagicLinkTicketCommandValidator()
    {
        _ = RuleFor(x => x.Message)
            .NotEmpty()
            .MaximumLength(5000);

        _ = RuleFor(x => x.AuthorName)
            .MaximumLength(150)
            .When(x => x.AuthorName is not null);

        _ = RuleFor(x => x.Attachments)
            .Must(attachments => attachments is null || attachments.Count <= MaxAttachments)
            .WithMessage("At most 5 attachments may be uploaded.");

        _ = RuleForEach(x => x.Attachments)
            .Must(file => file.Content.Length <= MaxAttachmentBytes)
            .WithMessage("Each attachment must be at most 10 MB.")
            .Must(file => PortalTicketMapper.HasAllowedExtension(file.FileName, AllowedExtensions))
            .WithMessage("Unsupported attachment file type.");
    }
}
