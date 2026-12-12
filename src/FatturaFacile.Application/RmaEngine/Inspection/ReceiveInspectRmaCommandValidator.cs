// <copyright file="ReceiveInspectRmaCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Application.RmaEngine.Authorizations;
using FatturaFacile.Domain.RmaEngine;
using FluentValidation;
using FluentValidation.Results;

namespace FatturaFacile.Application.RmaEngine.Inspection;

/// <summary>
/// Checks the body of a receipt or inspection (Laravel "ReceiveInspectRequest").
/// </summary>
public sealed class ReceiveInspectRmaCommandValidator : AbstractValidator<ReceiveInspectRmaCommand>
{
    /// <summary>The maximum number of lines.</summary>
    public const int MaxLines = 200;

    /// <summary>The channels of an operator.</summary>
    public static readonly IReadOnlyList<string> Sources = ["web", "wms"];

    /// <summary>
    /// Initializes a new instance of the <see cref="ReceiveInspectRmaCommandValidator"/> class.
    /// </summary>
    public ReceiveInspectRmaCommandValidator()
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

    private static void Check(List<ValidationFailure> failures, ReceiveInspectRmaCommand command)
    {
        ContractRules.OneOf(failures, "source", command.Source, Presence.Optional, Sources);
        _ = ContractRules.Filled(failures, "warehouse_id", command.WarehouseId, Presence.Optional);
        if (command.Lines.Value is not { } rows)
        {
            return;
        }

        if (rows.Count > MaxLines)
        {
            ContractRules.Add(failures, "lines", $"The lines field must not have more than {MaxLines.ToString(CultureInfo.InvariantCulture)} items.");
            return;
        }

        for (var index = 0; index < rows.Count; index++)
        {
            var prefix = "lines." + index.ToString(CultureInfo.InvariantCulture) + ".";
            var row = rows[index];
            _ = ContractRules.Filled(failures, prefix + "line_id", row.LineId, Presence.Required);
            ContractRules.Amount(failures, prefix + "received_qty", row.ReceivedQty, Presence.Optional, 0m, max: null);
            ContractRules.OneOf(failures, prefix + "disposition", row.Disposition, Presence.Optional, RmaEngineDispositions.All);
            _ = ContractRules.Filled(failures, prefix + "supplier_id", row.SupplierId, Presence.Optional);
            _ = ContractRules.Filled(failures, prefix + "warehouse_id", row.WarehouseId, Presence.Optional);
            ContractRules.Text(failures, prefix + "notes", row.Notes, Presence.Optional, RmaInspectionLog.NotesMaxLength);
            RmaAuthorizationLineRules.CheckPhotos(failures, row.Photos, prefix + "photos");
        }
    }
}
