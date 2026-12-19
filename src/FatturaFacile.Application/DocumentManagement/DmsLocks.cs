// <copyright file="DmsLocks.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.DocumentManagement;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>The rules of the check-out lock of a document.</summary>
public static class DmsLocks
{
    /// <summary>The minutes a lock lasts when the caller names no other time.</summary>
    public const int DefaultMinutes = 480;

    /// <summary>Tells whether somebody other than the viewer holds a lock that has not expired.</summary>
    /// <param name="document">The document.</param>
    /// <param name="viewer">The viewer.</param>
    /// <param name="now">The current time.</param>
    /// <returns>True when another user holds the document.</returns>
    public static bool HeldByOther(DmsDocument document, DmsViewer viewer, DateTime now)
    {
        ArgumentNullException.ThrowIfNull(document);
        ArgumentNullException.ThrowIfNull(viewer);
        return document.CheckedOutBy is { } holder && holder != viewer.UserId && (document.LockExpiresAt is null || document.LockExpiresAt > now);
    }

    /// <summary>Releases the lock of a document.</summary>
    /// <param name="document">The document.</param>
    public static void Release(DmsDocument document)
    {
        ArgumentNullException.ThrowIfNull(document);
        document.CheckedOutBy = null;
        document.CheckedOutAt = null;
        document.CheckoutNote = null;
        document.LockExpiresAt = null;
    }
}
