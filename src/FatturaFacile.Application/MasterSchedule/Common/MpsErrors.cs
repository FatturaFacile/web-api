// <copyright file="MpsErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.MasterSchedule.Common;

/// <summary>The errors of the master production schedule.</summary>
public static class MpsErrors
{
    /// <summary>The horizon does not exist.</summary>
    /// <returns>The exception.</returns>
    public static EntityNotFoundException HorizonNotFound() => new("mps_horizon_not_found", "The planning horizon was not found.", parameters: null);

    /// <summary>The item schedule does not exist.</summary>
    /// <returns>The exception.</returns>
    public static EntityNotFoundException ScheduleNotFound() => new("mps_schedule_not_found", "The item schedule was not found.", parameters: null);

    /// <summary>The bucket does not exist.</summary>
    /// <returns>The exception.</returns>
    public static EntityNotFoundException BucketNotFound() => new("mps_bucket_not_found", "The time bucket was not found.", parameters: null);

    /// <summary>The horizon code is taken.</summary>
    /// <returns>The exception.</returns>
    public static BusinessRuleViolationException DuplicateCode() => new("mps_horizon_code_taken", "A planning horizon with this code already exists.");

    /// <summary>The window has too many buckets.</summary>
    /// <returns>The exception.</returns>
    public static BusinessRuleViolationException TooManyBuckets() => new("mps_too_many_buckets", "The horizon needs too many buckets; use a coarser granularity or a shorter horizon.");

    /// <summary>The item is already planned.</summary>
    /// <returns>The exception.</returns>
    public static BusinessRuleViolationException DuplicateItem() => new("mps_item_already_planned", "The item is already planned in this horizon and warehouse.");

    /// <summary>The policy lacks its quantity.</summary>
    /// <returns>The exception.</returns>
    public static BusinessRuleViolationException LotQuantityRequired() => new("mps_lot_quantity_required", "The chosen lot sizing policy needs a quantity greater than zero.");

    /// <summary>A released schedule cannot be removed.</summary>
    /// <returns>The exception.</returns>
    public static BusinessRuleViolationException ScheduleReleased() => new("mps_schedule_released", "An item schedule released to MRP cannot be removed.");

    /// <summary>The bucket is frozen or released.</summary>
    /// <returns>The exception.</returns>
    public static BusinessRuleViolationException FrozenBucket() => new("mps_bucket_frozen", "The bucket is frozen or released; a management override is required to change it.");

    /// <summary>An override has no note.</summary>
    /// <returns>The exception.</returns>
    public static BusinessRuleViolationException NoteRequired() => new("mps_override_note_required", "A management override needs an audit note explaining the change.");

    /// <summary>The plan has blocking findings.</summary>
    /// <param name="findings">The findings.</param>
    /// <returns>The exception.</returns>
    public static BusinessRuleViolationException CannotRelease(string findings) => new(
        "mps_cannot_release",
        $"The plan cannot be released: {findings}.",
        new Dictionary<string, object?>(StringComparer.Ordinal) { ["findings"] = findings });

    /// <summary>The findings were not acknowledged.</summary>
    /// <returns>The exception.</returns>
    public static BusinessRuleViolationException AcknowledgementRequired() => new("mps_acknowledgement_required", "The plan has negative balances or capacity overloads; acknowledge them to release.");
}
