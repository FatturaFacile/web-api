// <copyright file="RetailSyncStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>The outcome of an offline sale.</summary>
public static class RetailSyncStatuses
{
    /// <summary>The sale was registered now.</summary>
    public const string Created = "created";

    /// <summary>The sale was already registered.</summary>
    public const string Duplicate = "duplicate";

    /// <summary>The server could not take the sale in.</summary>
    public const string Conflict = "conflict";
}
