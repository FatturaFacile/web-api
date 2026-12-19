// <copyright file="CaptureDocumentCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FluentValidation;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>Validates <see cref="CaptureDocumentCommand"/>.</summary>
public sealed class CaptureDocumentCommandValidator : AbstractValidator<CaptureDocumentCommand>
{
    private static readonly int[] Rotations = [0, 90, 180, 270];

    /// <summary>Initializes a new instance of the <see cref="CaptureDocumentCommandValidator"/> class.</summary>
    public CaptureDocumentCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) =>
        {
            DmsUploadRules.Check(command.File, required: true, DmsFileRules.Capture, DmsFileRules.MaxCaptureKilobytes, context);
            DmsUploadRules.MaxLength(command.Title, "title", 255, context);
            DmsUploadRules.MaxLength(command.DocumentType, "document_type", 100, context);
            DmsUploadRules.MaxLength(command.LinkableType, "linkable_type", 100, context);
            if (command.FolderId == Guid.Empty)
            {
                context.AddFailure("folder_id", "The folder id field must be a valid UUID.");
            }

            if (command.TagIds?.Any(t => t is null || t == Guid.Empty) == true)
            {
                context.AddFailure("tag_ids", "The tag ids field must contain valid UUIDs.");
            }

            if (command.LinkableType is not null && command.LinkableId is null)
            {
                context.AddFailure("linkable_id", "The linkable id field is required when linkable type is present.");
            }

            if (command.LinkableId is not null && string.IsNullOrWhiteSpace(command.LinkableType))
            {
                context.AddFailure("linkable_type", "The linkable type field is required when linkable id is present.");
            }

            CheckCapture(command.Capture, context);
        });
    }

    private static void CheckCapture(DmsCaptureInput? capture, ValidationContext<CaptureDocumentCommand> context)
    {
        if (capture is null)
        {
            return;
        }

        if (capture.Rotation is { } rotation && !Rotations.Contains(rotation))
        {
            context.AddFailure("capture.rotation", "The selected capture.rotation is invalid.");
        }

        if (capture.DeskewAngle is { } angle && angle is < -45m or > 45m)
        {
            context.AddFailure("capture.deskew_angle", "The capture.deskew angle field must be between -45 and 45.");
        }

        if (capture.Corners is { } corners)
        {
            if (corners.Count != 4)
            {
                context.AddFailure("capture.corners", "The capture.corners field must contain 4 items.");
            }

            for (var index = 0; index < corners.Count; index++)
            {
                CheckCoordinate(corners[index].X, string.Create(CultureInfo.InvariantCulture, $"capture.corners.{index}.x"), context);
                CheckCoordinate(corners[index].Y, string.Create(CultureInfo.InvariantCulture, $"capture.corners.{index}.y"), context);
            }
        }

        DmsUploadRules.MaxLength(capture.Device, "capture.device", 120, context);
        DmsUploadRules.MaxLength(capture.AppVersion, "capture.app_version", 40, context);
    }

    private static void CheckCoordinate(decimal? value, string field, ValidationContext<CaptureDocumentCommand> context)
    {
        if (value is null)
        {
            context.AddFailure(field, $"The {field} field is required.");
        }
        else if (value < 0m)
        {
            context.AddFailure(field, $"The {field} field must be at least 0.");
        }
    }
}
