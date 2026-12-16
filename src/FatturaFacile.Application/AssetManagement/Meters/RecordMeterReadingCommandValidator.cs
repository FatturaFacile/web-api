// <copyright file="RecordMeterReadingCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.RegularExpressions;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.AssetManagement.Common;
using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.AssetManagement.Meters;

/// <summary>Validates <see cref="RecordMeterReadingCommand"/> (Laravel "StoreMeterReadingRequest").</summary>
public sealed partial class RecordMeterReadingCommandValidator : AbstractValidator<RecordMeterReadingCommand>
{
    private const decimal MaxMoney = 9_999_999_999_999.99m;
    private const int CodeLimit = 40;
    private const int NotesLimit = 1000;

    /// <summary>Initializes a new instance of the <see cref="RecordMeterReadingCommandValidator"/> class.</summary>
    /// <param name="clock">The clock.</param>
    public RecordMeterReadingCommandValidator(IDateTimeProvider clock)
    {
        ArgumentNullException.ThrowIfNull(clock);
        this.Check((command, failures) =>
        {
            ContractRules.Text(failures, "meter_code", command.MeterCode, Presence.Required, CodeLimit);
            if (command.MeterCode.Value is { Length: > 0 } code && code.Length <= CodeLimit && !MeterCodePattern.IsMatch(code))
            {
                ContractRules.Add(failures, "meter_code", "The meter code field format is invalid.");
            }

            AssetRules.RequiredDecimalPlaces(failures, "reading_value", command.ReadingValue, 2, 0m, MaxMoney);
            ContractRules.Text(failures, "notes", command.Notes, Presence.Optional, NotesLimit);
            if (command.ReadAt.Value is { } readAt && readAt > clock.UtcNow)
            {
                ContractRules.Add(failures, "read_at", "The read at field must be a date before or equal to now.");
            }
        });
    }

    [GeneratedRegex("^[a-z0-9_]+$", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 250)]
    private static partial Regex MeterCodePattern { get; }
}
