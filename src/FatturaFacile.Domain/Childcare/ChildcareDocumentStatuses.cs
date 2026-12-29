// <copyright file="ChildcareDocumentStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Childcare;

/// <summary>The statuses of a document of a child.</summary>
public static class ChildcareDocumentStatuses
{
    /// <summary>Asked from the family, no file yet.</summary>
    public const string Requested = "requested";

    /// <summary>The file is in the folder.</summary>
    public const string Returned = "returned";

    /// <summary>Signed by a guardian.</summary>
    public const string SignedByGuardian = "signed";
}
