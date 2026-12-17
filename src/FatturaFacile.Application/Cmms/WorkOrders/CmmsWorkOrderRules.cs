// <copyright file="CmmsWorkOrderRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Cmms;
using FluentValidation.Results;

namespace FatturaFacile.Application.Cmms.WorkOrders;

/// <summary>The input rules of a work order.</summary>
internal static class CmmsWorkOrderRules
{
    /// <summary>The longest free text.</summary>
    public const int TextLimit = 5000;

    /// <summary>The longest failure mode.</summary>
    public const int FailureModeLimit = 60;

    /// <summary>The largest part quantity.</summary>
    public const decimal MaxQuantity = 9_999_999_999m;

    private const int TitleLimit = 200;

    /// <summary>Checks the fields of a work order.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="fields">The fields.</param>
    /// <param name="required">Whether asset and title are required.</param>
    public static void Check(ICollection<ValidationFailure> failures, CmmsWorkOrderFields fields, Presence required)
    {
        if (required == Presence.Required)
        {
            _ = ContractRules.Filled(failures, "asset_id", fields.AssetId, Presence.Required);
        }

        // A title may be left out of a change, never cleared.
        if (required == Presence.Required || fields.Title.HasValue)
        {
            ContractRules.Text(failures, "title", fields.Title, Presence.Required, TitleLimit);
        }

        Text(failures, "description", fields.Description, TextLimit);
        Text(failures, "failure_mode", fields.FailureMode, FailureModeLimit);
        Text(failures, "symptom", fields.Symptom, TextLimit);
        Text(failures, "root_cause", fields.RootCause, TextLimit);
        Text(failures, "resolution_notes", fields.ResolutionNotes, TextLimit);
        ContractRules.OneOf(failures, "priority", fields.Priority, Presence.Optional, CmmsPlanVocabulary.Priorities);
    }

    /// <summary>Refuses a field that a change cannot carry.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="field">The field name.</param>
    /// <param name="sent">Whether it was sent.</param>
    public static void Prohibit(ICollection<ValidationFailure> failures, string field, bool sent)
    {
        if (sent)
        {
            ContractRules.Add(failures, field, "The field cannot be changed.");
        }
    }

    private static void Text(ICollection<ValidationFailure> failures, string field, Optional<string?> value, int limit) =>
        ContractRules.Text(failures, field, value, Presence.Optional, limit);
}
