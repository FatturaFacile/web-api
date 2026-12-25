// <copyright file="CustomsRetrievalStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Customs;

/// <summary>The statuses of a retrieval run.</summary>
public static class CustomsRetrievalStatuses
{
    /// <summary>Under way.</summary>
    public const string Running = "running";

    /// <summary>Every listed decision was handled.</summary>
    public const string Completed = "completed";

    /// <summary>Some decisions failed.</summary>
    public const string Partial = "partial";

    /// <summary>The channel could not be read.</summary>
    public const string Failed = "failed";
}
