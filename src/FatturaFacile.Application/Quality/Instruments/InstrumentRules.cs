// <copyright file="InstrumentRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation.Results;

namespace FatturaFacile.Application.Quality.Instruments;

/// <summary>The input rules of instruments and calibrations.</summary>
public static class InstrumentRules
{
    private const decimal Bound = 999_999_999m;

    /// <summary>Checks the fields of an instrument.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="body">The fields.</param>
    /// <param name="creating">Whether the instrument is being registered.</param>
    public static void Check(ICollection<ValidationFailure> failures, InstrumentFields body, bool creating)
    {
        ArgumentNullException.ThrowIfNull(failures);
        ArgumentNullException.ThrowIfNull(body);
        var required = creating ? Presence.Required : Presence.RequiredWhenSent;
        ContractRules.Text(failures, "code", body.Code, required, 40);
        ContractRules.Text(failures, "name", body.Name, required, 190);
        ContractRules.Text(failures, "serial_number", body.SerialNumber, Presence.Optional, 80);
        ContractRules.Text(failures, "manufacturer", body.Manufacturer, Presence.Optional, 120);
        ContractRules.Text(failures, "location", body.Location, Presence.Optional, 120);
        ContractRules.Text(failures, "unit", body.Unit, Presence.Optional, 20);
        ContractRules.Text(failures, "notes", body.Notes, Presence.Optional, 2000);
        ContractRules.Amount(failures, "range_min", body.RangeMin, Presence.Optional, -Bound, Bound);
        ContractRules.Amount(failures, "range_max", body.RangeMax, Presence.Optional, -Bound, Bound);
        ContractRules.Amount(failures, "tolerance", body.Tolerance, Presence.Optional, 0m, Bound);
        if (body.RangeMin.Value is { } low && body.RangeMax.Value is { } high && high < low)
        {
            ContractRules.Add(failures, "range_max", "The range max field must be greater than or equal to " + low.ToString(CultureInfo.InvariantCulture) + ".");
        }

        ContractRules.WholeNumber(failures, "calibration_interval_days", body.CalibrationIntervalDays, required, 1);
        if (body.CalibrationIntervalDays.Value > 3650)
        {
            ContractRules.Add(failures, "calibration_interval_days", "The calibration interval days field must be between 1 and 3650.");
        }
    }

    /// <summary>Checks the fields of a calibration.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="body">The calibration.</param>
    public static void Check(ICollection<ValidationFailure> failures, RecordCalibrationCommand body)
    {
        ArgumentNullException.ThrowIfNull(failures);
        ArgumentNullException.ThrowIfNull(body);
        _ = ContractRules.Filled(failures, "calibrated_on", body.CalibratedOn, Presence.Required);
        if (body.NextDueOn.Value is { } due && body.CalibratedOn.Value is { } day && due <= day)
        {
            ContractRules.Add(failures, "next_due_on", "The next due on field must be a date after calibrated on.");
        }

        ContractRules.OneOf(failures, "result", body.Result, Presence.Required, Domain.Quality.QualityVocabulary.CalibrationResults);
        ContractRules.OneOf(failures, "decision_rule", body.DecisionRule, Presence.Optional, Domain.Quality.QualityVocabulary.DecisionRules);
        ContractRules.Amount(failures, "as_found_error", body.AsFoundError, Presence.Optional, -Bound, Bound);
        ContractRules.Amount(failures, "as_left_error", body.AsLeftError, Presence.Optional, -Bound, Bound);
        ContractRules.Amount(failures, "expanded_uncertainty", body.ExpandedUncertainty, Presence.Optional, 0m, Bound);
        var coverage = body.ExpandedUncertainty.Value is null ? Presence.Optional : Presence.Required;
        ContractRules.Amount(failures, "coverage_factor", body.CoverageFactor, coverage, 1m, 10m);
        ContractRules.Text(failures, "laboratory", body.Laboratory, Presence.Optional, 160);
        ContractRules.Text(failures, "reference_standard", body.ReferenceStandard, Presence.Optional, 160);
        ContractRules.Text(failures, "traceability_reference", body.TraceabilityReference, Presence.Optional, 160);
        ContractRules.Text(failures, "certificate_number", body.CertificateNumber, Presence.Optional, 80);
        ContractRules.Text(failures, "notes", body.Notes, Presence.Optional, 2000);
        if (body.CertificateDocumentId.Value is not null)
        {
            // The document management system is not ported: there is no document to point at.
            ContractRules.Add(failures, "certificate_document_id", "The selected certificate document id is invalid.");
        }
    }

    /// <summary>Refuses a pass that the error found does not allow.</summary>
    /// <param name="request">The calibration.</param>
    /// <param name="tolerance">The tolerance of the instrument.</param>
    /// <exception cref="Domain.Exceptions.FieldRuleViolationException">The result contradicts the error.</exception>
    public static void CheckConformity(RecordCalibrationCommand request, decimal? tolerance)
    {
        ArgumentNullException.ThrowIfNull(request);
        if (!string.Equals(request.Result.Value, Domain.Quality.QualityVocabulary.Pass, StringComparison.Ordinal)
            || tolerance is not { } limit || request.AsFoundError.Value is not { } error)
        {
            return;
        }

        if (Math.Abs(error) > limit)
        {
            throw Quality.Common.QualityErrors.ErrorExceedsTolerance();
        }

        // Guard band (ISO/IEC 17025 7.8.6): the error plus the expanded uncertainty must stay inside the tolerance.
        if (string.Equals(request.DecisionRule.Value, Domain.Quality.QualityVocabulary.GuardBand, StringComparison.Ordinal)
            && request.ExpandedUncertainty.Value is { } uncertainty && Math.Abs(error) + uncertainty > limit)
        {
            throw Quality.Common.QualityErrors.GuardBandExceeded();
        }
    }
}
