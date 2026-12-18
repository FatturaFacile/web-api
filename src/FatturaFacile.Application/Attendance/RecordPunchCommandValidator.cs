// <copyright file="RecordPunchCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Attendance;
using FluentValidation;

namespace FatturaFacile.Application.Attendance;

/// <summary>Validates <see cref="RecordPunchCommand"/>.</summary>
public sealed class RecordPunchCommandValidator : AbstractValidator<RecordPunchCommand>
{
    private const int MaximumAccuracyMeters = 100000;

    /// <summary>Initializes a new instance of the <see cref="RecordPunchCommandValidator"/> class.</summary>
    public RecordPunchCommandValidator()
    {
        this.Check<RecordPunchCommand>((command, failures) =>
        {
            ContractRules.OneOf(failures, "event_type", command.Kind, Presence.Required, AttPunchKinds.All);
            ContractRules.OneOf(failures, "work_mode", command.WorkMode, command.RequireWorkMode ? Presence.Required : Presence.Optional, AttWorkModes.All);
            ContractRules.OneOf(failures, "channel", command.Channel, Presence.Optional, AttChannels.Employee);
            ContractRules.Amount(failures, "latitude", command.Latitude, Presence.Optional, -90m, 90m);
            ContractRules.Amount(failures, "longitude", command.Longitude, Presence.Optional, -180m, 180m);
            if ((command.Latitude.Or(fallback: null) is null) != (command.Longitude.Or(fallback: null) is null))
            {
                ContractRules.Add(failures, command.Latitude.Or(fallback: null) is null ? "latitude" : "longitude", "The latitude and the longitude must be sent together.");
            }

            ContractRules.WholeNumber(failures, "accuracy_meters", command.AccuracyMeters, Presence.Optional, 0);
            if (command.AccuracyMeters.Or(fallback: null) > MaximumAccuracyMeters)
            {
                ContractRules.Add(failures, "accuracy_meters", "The accuracy meters field must not be greater than 100000.");
            }

            ContractRules.Text(failures, "wifi_ssid", command.WifiSsid, Presence.Optional, 64);
            ContractRules.Text(failures, "badge_or_device_identifier", command.BadgeOrDeviceIdentifier, Presence.Optional, 120);
            ContractRules.Text(failures, "device_info", command.DeviceInfo, Presence.Optional, 255);
            ContractRules.Text(failures, "notes", command.Notes, Presence.Optional, 1000);
        });
    }
}
