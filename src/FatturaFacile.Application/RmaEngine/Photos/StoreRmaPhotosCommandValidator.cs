// <copyright file="StoreRmaPhotosCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;
using FluentValidation.Results;

namespace FatturaFacile.Application.RmaEngine.Photos;

/// <summary>
/// Checks an upload of evidence photos (Laravel "UploadPhotosRequest").
/// </summary>
public sealed class StoreRmaPhotosCommandValidator : AbstractValidator<StoreRmaPhotosCommand>
{
    /// <summary>The kinds of photo.</summary>
    public static readonly IReadOnlyList<string> Kinds = ["customer", "warehouse"];

    /// <summary>
    /// Initializes a new instance of the <see cref="StoreRmaPhotosCommandValidator"/> class.
    /// </summary>
    public StoreRmaPhotosCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) =>
        {
            var failures = new List<ValidationFailure>();
            Check(failures, command);
            foreach (var failure in failures)
            {
                context.AddFailure(failure);
            }
        });
    }

    private static void Check(List<ValidationFailure> failures, StoreRmaPhotosCommand command)
    {
        ContractRules.OneOf(failures, "kind", command.Kind, Presence.Optional, Kinds);
        if (command.Photos.Count == 0)
        {
            ContractRules.Add(failures, "photos", "The photos field is required.");
            return;
        }

        if (command.Photos.Count > RmaPhotoUpload.MaxFiles)
        {
            ContractRules.Add(failures, "photos", $"The photos field must not have more than {RmaPhotoUpload.MaxFiles.ToString(CultureInfo.InvariantCulture)} items.");
            return;
        }

        for (var index = 0; index < command.Photos.Count; index++)
        {
            var field = "photos." + index.ToString(CultureInfo.InvariantCulture);
            var photo = command.Photos[index];
            if (RmaPhotoUpload.ExtensionOf(photo.ContentType) is null)
            {
                ContractRules.Add(failures, field, "The photo must be an image (JPEG, PNG, GIF or WebP).");
            }
            else if (photo.Content.Length > RmaPhotoUpload.MaxKilobytes * 1024L)
            {
                ContractRules.Add(failures, field, $"The photo must not be greater than {RmaPhotoUpload.MaxKilobytes.ToString(CultureInfo.InvariantCulture)} kilobytes.");
            }
        }
    }
}
