// <copyright file="CvParseStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.HumanResources;

/// <summary>The parse statuses of the CV of a candidate application.</summary>
public static class CvParseStatuses
{
    /// <summary>The CV is stored and waits to be parsed.</summary>
    public const string Pending = "pending";

    /// <summary>The candidate sent no CV.</summary>
    public const string NotProvided = "not_provided";
}
