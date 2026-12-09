// <copyright file="SignWaiverCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AdventureParks.Waivers;

/// <summary>
/// Signs the waiver of a booking from its public link, for the signer and the minors. Every field is optional in the type system
/// so that a wrongly typed value can be reported together with the other errors; the validator enforces the required ones.
/// </summary>
public sealed record SignWaiverCommand : ICommand<SignedWaiverDto>, ITransactionalRequest
{
    /// <summary>Gets the public token of the booking link.</summary>
    public string? Token { get; init; }

    /// <summary>Gets the adult who signs.</summary>
    public WaiverSignerInput? Signer { get; init; }

    /// <summary>Gets the minors the signer answers for.</summary>
    public IReadOnlyList<WaiverMinorInput>? Minors { get; init; }

    /// <summary>Gets the signature image as a data URI.</summary>
    public string? SignatureData { get; init; }

    /// <summary>Gets whether the park rules were accepted.</summary>
    public bool? AcceptedRules { get; init; }

    /// <summary>Gets the language of the signing.</summary>
    public string? Locale { get; init; }

    /// <summary>Gets the IP address of the signer.</summary>
    public string? IpAddress { get; init; }

    /// <summary>Gets the user agent of the signer.</summary>
    public string? UserAgent { get; init; }
}
