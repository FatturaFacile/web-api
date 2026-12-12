// <copyright file="RmaAuthorizationLineRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.RmaEngine;
using FluentValidation.Results;

namespace FatturaFacile.Application.RmaEngine.Authorizations;

/// <summary>
/// The rules of the lines of a return request (Laravel "CreateRmaRequest" line rules).
/// </summary>
public static class RmaAuthorizationLineRules
{
    /// <summary>The most lines a return can have.</summary>
    public const int MaxLines = 200;

    /// <summary>The most photos a line can have.</summary>
    public const int MaxPhotos = 10;

    /// <summary>The longest stored path of a photo.</summary>
    public const int PathMaxLength = 300;

    /// <summary>The longest name of a photo.</summary>
    public const int NameMaxLength = 200;

    /// <summary>The largest quantity of a line.</summary>
    public const decimal MaxQuantity = 99_999_999m;

    private static readonly string[] PhotoKinds = ["customer", "warehouse"];

    /// <summary>
    /// Checks a list of photo references (at most 10, each with a path, an optional name and an optional kind).
    /// </summary>
    /// <param name="failures">The failures to add to.</param>
    /// <param name="input">The photos.</param>
    /// <param name="field">The field of the list.</param>
    public static void CheckPhotos(ICollection<ValidationFailure> failures, Optional<IReadOnlyList<RmaPhotoInput>?> input, string field)
    {
        if (input.Value is not { } photos)
        {
            return;
        }

        if (photos.Count > MaxPhotos)
        {
            ContractRules.Add(failures, field, $"The {ContractRules.Label(field)} field must not have more than {MaxPhotos.ToString(CultureInfo.InvariantCulture)} items.");
            return;
        }

        for (var index = 0; index < photos.Count; index++)
        {
            var prefix = field + "." + index.ToString(CultureInfo.InvariantCulture) + ".";
            ContractRules.Text(failures, prefix + "path", photos[index].Path, Presence.Required, PathMaxLength);
            ContractRules.Text(failures, prefix + "name", photos[index].Name, Presence.Optional, NameMaxLength);
            ContractRules.OneOf(failures, prefix + "kind", photos[index].Kind, Presence.Optional, PhotoKinds);
        }
    }

    /// <summary>
    /// Checks the lines of a return request.
    /// </summary>
    /// <param name="failures">The failures.</param>
    /// <param name="input">The lines.</param>
    public static void Lines(ICollection<ValidationFailure> failures, Optional<IReadOnlyList<RmaAuthorizationLineInput>?> input)
    {
        ArgumentNullException.ThrowIfNull(failures);
        var rows = input.Value;
        if (rows is null)
        {
            ContractRules.Add(failures, "lines", "The lines field is required.");
            return;
        }

        if (rows.Count == 0)
        {
            ContractRules.Add(failures, "lines", "The lines field must have at least 1 items.");
            return;
        }

        if (rows.Count > MaxLines)
        {
            ContractRules.Add(failures, "lines", $"The lines field must not have more than {MaxLines.ToString(CultureInfo.InvariantCulture)} items.");
            return;
        }

        for (var index = 0; index < rows.Count; index++)
        {
            Line(failures, rows[index], "lines." + index.ToString(CultureInfo.InvariantCulture) + ".");
        }
    }

    private static void Line(ICollection<ValidationFailure> failures, RmaAuthorizationLineInput row, string prefix)
    {
        _ = ContractRules.Filled(failures, prefix + "source_line_id", row.SourceLineId, Presence.Required);
        ContractRules.Amount(failures, prefix + "requested_qty", row.RequestedQty, Presence.Required, 0m, MaxQuantity, minExclusive: true);
        ContractRules.OneOf(failures, prefix + "return_reason_code", row.ReturnReasonCode, Presence.Required, RmaEngineReasons.All);
        ContractRules.Text(failures, prefix + "lot_number", row.LotNumber, Presence.Optional, RmaAuthorizationLine.IdentifierMaxLength);
        ContractRules.Text(failures, prefix + "serial_number", row.SerialNumber, Presence.Optional, RmaAuthorizationLine.IdentifierMaxLength);
        CheckPhotos(failures, row.PhotoAttachments, prefix + "photo_attachments");
    }
}
