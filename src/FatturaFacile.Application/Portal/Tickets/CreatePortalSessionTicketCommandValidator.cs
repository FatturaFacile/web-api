// <copyright file="CreatePortalSessionTicketCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Portal.Tickets;

/// <summary>
/// Validates <see cref="CreatePortalSessionTicketCommand"/>.
/// </summary>
public sealed class CreatePortalSessionTicketCommandValidator : AbstractValidator<CreatePortalSessionTicketCommand>
{
    private const int MaxAttachments = 5;
    private const int MaxAttachmentBytes = 10 * 1024 * 1024;

    private static readonly string[] AllowedKinds = ["inquiry", "invoice_dispute", "defective_goods"];

    private static readonly string[] AllowedExtensions =
    [
        ".pdf", ".jpg", ".jpeg", ".png", ".webp", ".txt", ".csv", ".xlsx", ".docx",
    ];

    /// <summary>
    /// Initializes a new instance of the <see cref="CreatePortalSessionTicketCommandValidator"/> class.
    /// </summary>
    public CreatePortalSessionTicketCommandValidator()
    {
        _ = RuleFor(x => x.Kind)
            .NotEmpty()
            .Must(kind => AllowedKinds.Contains(kind, StringComparer.Ordinal))
            .WithMessage("Kind must be one of: inquiry, invoice_dispute, defective_goods.");

        _ = RuleFor(x => x.Subject)
            .NotEmpty()
            .MaximumLength(200);

        _ = RuleFor(x => x.Description)
            .NotEmpty()
            .MaximumLength(5000);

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
