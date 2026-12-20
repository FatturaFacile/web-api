// <copyright file="DmsSources.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.DocumentManagement;

/// <summary>Where a document or a version came from.</summary>
public static class DmsSources
{
    /// <summary>Uploaded through the web application.</summary>
    public const string Web = "web";

    /// <summary>Scanned with the camera of a device.</summary>
    public const string Capture = "capture";

    /// <summary>Imported from the attachment of another record.</summary>
    public const string Attachment = "attachment";

    /// <summary>Created by restoring an earlier version.</summary>
    public const string Restore = "restore";

    /// <summary>Created by sealing a book or the payslips of a month in the preservation archive.</summary>
    public const string Preservation = "preservation";
}
