// <copyright file="IntrastatFileRequest.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Intrastat;

/// <summary>What is needed to build a declaration file, as sent by the client.</summary>
public sealed record IntrastatFileRequest
{
    /// <summary>Gets the kind of file, see <see cref="Domain.Intrastat.IntrastatFileChannels"/>.</summary>
    public Optional<string?> Channel { get; init; }

    /// <summary>Gets the user code of the sender at the customs office; required for the "customs" file.</summary>
    public Optional<string?> UserCode { get; init; }

    /// <summary>Gets the code of the customs section.</summary>
    public Optional<string?> CustomsSectionCode { get; init; }

    /// <summary>Gets the code of the sender.</summary>
    public Optional<string?> SenderCode { get; init; }

    /// <summary>Gets the progressive of the site; required for the "customs" file.</summary>
    public Optional<int?> SiteProgressive { get; init; }

    /// <summary>Gets the date of the transmission; today when it is not sent.</summary>
    public Optional<DateOnly?> TransmissionDate { get; init; }

    /// <summary>Gets the two characters that tell the files of the same day apart; "01" when they are not sent.</summary>
    public Optional<string?> Sequence { get; init; }
}
