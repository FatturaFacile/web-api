// <copyright file="CreateInventoryCountCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Application.Platform.Access;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.Inventory.Counts;

/// <summary>
/// Validates <see cref="CreateInventoryCountCommand"/> (the legacy "CreateInventoryCountSessionRequest").
/// </summary>
public sealed class CreateInventoryCountCommandValidator : AbstractValidator<CreateInventoryCountCommand>
{
    private const int MaxBins = 5000;

    /// <summary>
    /// Initializes a new instance of the <see cref="CreateInventoryCountCommandValidator"/> class.
    /// </summary>
    /// <param name="warehouses">The warehouses.</param>
    /// <param name="zones">The warehouse zones.</param>
    /// <param name="bins">The warehouse bins.</param>
    /// <param name="users">The user directory.</param>
    /// <param name="clock">The clock.</param>
    public CreateInventoryCountCommandValidator(
        IRepository<Warehouse> warehouses,
        IRepository<WarehouseZone> zones,
        IRepository<WarehouseBin> bins,
        IUserDirectory users,
        IDateTimeProvider clock)
    {
        ArgumentNullException.ThrowIfNull(warehouses);
        ArgumentNullException.ThrowIfNull(zones);
        ArgumentNullException.ThrowIfNull(bins);
        ArgumentNullException.ThrowIfNull(users);
        ArgumentNullException.ThrowIfNull(clock);
        this.Required(c => c.WarehouseId.Value, "warehouse_id");
        this.Exists(c => c.WarehouseId.Value, "warehouse_id", warehouses);
        this.Required(c => c.CountType.Value, "count_type");
        this.OneOf(c => c.CountType.Value, "count_type", InventoryCountSession.CountTypes.ToArray());
        this.Required(c => c.ScheduledDate.Value, "scheduled_date");
        this.Exists(c => c.WarehouseZoneId.Value, "warehouse_zone_id", zones);
        _ = RuleFor(c => c.BinIds.Value)
            .Must(ids => ids is null || ids.Count <= MaxBins)
            .WithMessage($"The bin ids field must not have more than {MaxBins.ToString(CultureInfo.InvariantCulture)} items.")
            .OverridePropertyName("bin_ids");
        _ = RuleFor(c => c.BinIds.Value)
            .CustomAsync(async (ids, context, ct) =>
            {
                for (var index = 0; ids is not null && index < ids.Count; index++)
                {
                    var key = $"bin_ids.{index.ToString(CultureInfo.InvariantCulture)}";
                    if (!Guid.TryParseExact(ids[index], "D", out var id))
                    {
                        context.AddFailure(key, $"The {InventoryRules.Label(key)} field must be a valid UUID.");
                    }
                    else if (!await bins.AnyAsync(b => b.Id == id, ct).ConfigureAwait(false))
                    {
                        context.AddFailure(key, $"The selected {InventoryRules.Label(key)} is invalid.");
                    }
                }
            });
        _ = RuleFor(c => c.AssignedTo.Value)
            .MustAsync(async (id, ct) => id is null || await users.FindAsync(id.Value, ct).ConfigureAwait(false) is not null)
            .WithMessage("The selected assigned to is invalid.")
            .OverridePropertyName("assigned_to");
        this.MaxLength(c => c.Notes.Value, "notes", InventoryCountSession.NotesMaxLength);
        _ = RuleFor(c => c.EffectiveAt.Value)
            .Must(at => at is null || at <= clock.UtcNow)
            .WithMessage("The effective at field must be a date before or equal to now.")
            .OverridePropertyName("effective_at");
    }
}
