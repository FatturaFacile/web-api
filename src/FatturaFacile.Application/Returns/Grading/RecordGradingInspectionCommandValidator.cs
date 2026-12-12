// <copyright file="RecordGradingInspectionCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Returns;
using FluentValidation;
using FluentValidation.Results;

namespace FatturaFacile.Application.Returns.Grading;

/// <summary>
/// Validates <see cref="RecordGradingInspectionCommand"/> (Laravel "ReturnGradingStoreRequest"). The work order status, a free string
/// in Laravel, must be one of the statuses of a work order.
/// </summary>
public sealed class RecordGradingInspectionCommandValidator : AbstractValidator<RecordGradingInspectionCommand>
{
    /// <summary>The largest quantity.</summary>
    public const decimal MaxQuantity = 1_000_000_000m;

    /// <summary>
    /// Initializes a new instance of the <see cref="RecordGradingInspectionCommandValidator"/> class.
    /// </summary>
    public RecordGradingInspectionCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) =>
        {
            var failures = new List<ValidationFailure>();
            _ = ContractRules.Filled(failures, "customer_return_id", command.CustomerReturnId, Presence.Optional);
            _ = ContractRules.Filled(failures, "customer_return_line_id", command.CustomerReturnLineId, Presence.Optional);
            _ = ContractRules.Filled(failures, "rma_id", command.RmaId, Presence.Optional);
            _ = ContractRules.Filled(failures, "rma_line_id", command.RmaLineId, Presence.Optional);
            _ = ContractRules.Filled(failures, "product_id", command.ProductId, Presence.Required);
            ContractRules.Text(failures, "serial_number", command.SerialNumber, Presence.Optional, ReturnGradingInspection.IdentifierMaxLength);
            ContractRules.Text(failures, "lot_number", command.LotNumber, Presence.Optional, ReturnGradingInspection.IdentifierMaxLength);
            ContractRules.Amount(failures, "quantity_inspected", command.QuantityInspected, Presence.Required, 0m, MaxQuantity, minExclusive: true);
            ContractRules.OneOf(failures, "grade", command.Grade, Presence.Required, ReturnGrades.All);
            ContractRules.OneOf(failures, "disposition", command.Disposition, Presence.Required, GradingDispositions.All);
            ContractRules.Amount(failures, "original_unit_cost", command.OriginalUnitCost, Presence.Optional, 0m, RefurbishedItem.MaxAmount);
            ContractRules.Amount(failures, "devaluation_percent", command.DevaluationPercent, Presence.Optional, 0m, 100m);
            ContractRules.Amount(failures, "refurbishment_cost", command.RefurbishmentCost, Presence.Optional, 0m, RefurbishedItem.MaxAmount);
            ContractRules.Amount(failures, "suggested_sale_price", command.SuggestedSalePrice, Presence.Optional, 0m, RefurbishedItem.MaxAmount);
            _ = ContractRules.Filled(failures, "target_warehouse_id", command.TargetWarehouseId, Presence.Optional);
            _ = ContractRules.Filled(failures, "supplier_id", command.SupplierId, Presence.Optional);
            ContractRules.Text(failures, "inspector_notes", command.InspectorNotes, Presence.Optional, ReturnGradingInspection.NotesMaxLength);
            ContractRules.OneOf(failures, "work_order_status", command.WorkOrderStatus, Presence.Optional, RefurbishedWorkOrderStatuses.All);
            PhotoUrls(failures, command);
            foreach (var failure in failures)
            {
                context.AddFailure(failure);
            }
        });
    }

    private static void PhotoUrls(List<ValidationFailure> failures, RecordGradingInspectionCommand command)
    {
        var urls = command.PhotoUrls.Value;
        if (urls is null)
        {
            ContractRules.Add(failures, "photo_urls", "The photo urls field is required.");
            return;
        }

        if (urls.Count == 0)
        {
            ContractRules.Add(failures, "photo_urls", "The photo urls field must have at least 1 items.");
            return;
        }

        for (var index = 0; index < urls.Count; index++)
        {
            var key = "photo_urls." + index.ToString(CultureInfo.InvariantCulture);
            if (string.IsNullOrWhiteSpace(urls[index]))
            {
                ContractRules.Add(failures, key, $"The {ContractRules.Label(key)} field is required.");
            }
            else if (urls[index].Length > ReturnPhotoUrls.MaxLength)
            {
                ContractRules.Add(failures, key, $"The {ContractRules.Label(key)} field must not be greater than {ReturnPhotoUrls.MaxLength.ToString(CultureInfo.InvariantCulture)} characters.");
            }
        }
    }
}
