// <copyright file="RecordCalibrationCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Quality.Instruments;

/// <summary>Records a calibration of an instrument.</summary>
/// <param name="InstrumentId">The instrument.</param>
/// <param name="NonconformityTitle">The title of the non-conformity of an out of tolerance result, with :code.</param>
/// <param name="NonconformityDescription">Its description, with :code and :date.</param>
public sealed record RecordCalibrationCommand(Guid InstrumentId, string NonconformityTitle, string NonconformityDescription) : ICommand<CalibrationDto>, ITransactionalRequest
{
    /// <summary>Gets the calibration day.</summary>
    public Optional<DateOnly?> CalibratedOn { get; init; }

    /// <summary>Gets the next due day; defaults to the interval.</summary>
    public Optional<DateOnly?> NextDueOn { get; init; }

    /// <summary>Gets the result.</summary>
    public Optional<string?> Result { get; init; }

    /// <summary>Gets the error found.</summary>
    public Optional<decimal?> AsFoundError { get; init; }

    /// <summary>Gets the error left.</summary>
    public Optional<decimal?> AsLeftError { get; init; }

    /// <summary>Gets the laboratory.</summary>
    public Optional<string?> Laboratory { get; init; }

    /// <summary>Gets the certificate number.</summary>
    public Optional<string?> CertificateNumber { get; init; }

    /// <summary>Gets the certificate document.</summary>
    public Optional<Guid?> CertificateDocumentId { get; init; }

    /// <summary>Gets the expanded uncertainty.</summary>
    public Optional<decimal?> ExpandedUncertainty { get; init; }

    /// <summary>Gets the coverage factor.</summary>
    public Optional<decimal?> CoverageFactor { get; init; }

    /// <summary>Gets the reference standard.</summary>
    public Optional<string?> ReferenceStandard { get; init; }

    /// <summary>Gets the traceability reference.</summary>
    public Optional<string?> TraceabilityReference { get; init; }

    /// <summary>Gets the decision rule.</summary>
    public Optional<string?> DecisionRule { get; init; }

    /// <summary>Gets the notes.</summary>
    public Optional<string?> Notes { get; init; }
}
