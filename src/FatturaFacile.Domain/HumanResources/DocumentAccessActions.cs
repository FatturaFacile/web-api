// <copyright file="DocumentAccessActions.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.HumanResources;

/// <summary>What can happen to a delivered document.</summary>
public static class DocumentAccessActions
{
    /// <summary>The document was published.</summary>
    public const string Published = "published";

    /// <summary>The document was opened.</summary>
    public const string Viewed = "viewed";

    /// <summary>The document was downloaded.</summary>
    public const string Downloaded = "downloaded";
}
