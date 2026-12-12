// <copyright file="ListDockAppointmentsQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Wms;
using FluentValidation;
using FluentValidation.Results;

namespace FatturaFacile.Application.Wms.DockAppointments;

/// <summary>
/// Validates <see cref="ListDockAppointmentsQuery"/> (the inline rules of the Laravel "DockAppointmentController::index").
/// </summary>
public sealed class ListDockAppointmentsQueryValidator : AbstractValidator<ListDockAppointmentsQuery>
{
    private const int SearchMaxLength = 100;
    private static readonly string[] Directions = [WmsDockDirections.Inbound, WmsDockDirections.Outbound];

    /// <summary>
    /// Initializes a new instance of the <see cref="ListDockAppointmentsQueryValidator"/> class.
    /// </summary>
    public ListDockAppointmentsQueryValidator()
    {
        this.Check((query, failures) =>
        {
            CheckUuid(failures, "warehouse_id", query.WarehouseId);
            CheckUuid(failures, "dock_door_id", query.DockDoorId);
            if (!string.IsNullOrEmpty(query.Direction) && !Directions.Contains(query.Direction, StringComparer.Ordinal))
            {
                ContractRules.Add(failures, "direction", "The selected direction is invalid.");
            }

            if (!string.IsNullOrEmpty(query.Status) && !WmsDockAppointmentStatuses.All.Contains(query.Status, StringComparer.Ordinal))
            {
                ContractRules.Add(failures, "status", "The selected status is invalid.");
            }

            CheckDay(failures, "from", query.From);
            CheckDay(failures, "to", query.To);
            if (query.Search is { Length: > SearchMaxLength })
            {
                ContractRules.Add(failures, "search", "The search field must not be greater than 100 characters.");
            }
        });
    }

    private static void CheckUuid(ICollection<ValidationFailure> failures, string field, string? value)
    {
        if (!string.IsNullOrEmpty(value) && !Guid.TryParse(value, out _))
        {
            ContractRules.Add(failures, field, $"The {ContractRules.Label(field)} field must be a valid UUID.");
        }
    }

    private static void CheckDay(ICollection<ValidationFailure> failures, string field, string? value)
    {
        if (!string.IsNullOrEmpty(value) && !DateOnly.TryParseExact(value, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out _))
        {
            ContractRules.Add(failures, field, $"The {field} field must match the format Y-m-d.");
        }
    }
}
