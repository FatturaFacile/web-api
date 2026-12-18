// <copyright file="RpCertificationStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ResourceCapacity;

/// <summary>The states of the certificate a skill requires.</summary>
public static class RpCertificationStatuses
{
    /// <summary>The skill needs no certificate.</summary>
    public const string NotRequired = "not_required";

    /// <summary>No certificate is on record.</summary>
    public const string Missing = "missing";
}
