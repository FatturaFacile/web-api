// <copyright file="CatalogFieldKind.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Associations.Catalogs;

/// <summary>The value type of a catalog field.</summary>
public enum CatalogFieldKind
{
    /// <summary>A text.</summary>
    Text = 0,

    /// <summary>A yes/no flag.</summary>
    Flag = 1,

    /// <summary>A whole number.</summary>
    WholeNumber = 2,

    /// <summary>A decimal number.</summary>
    Fraction = 3,

    /// <summary>A calendar day.</summary>
    Date = 4,

    /// <summary>A date and time, stored in UTC.</summary>
    Moment = 5,

    /// <summary>The identifier of another record.</summary>
    Reference = 6,

    /// <summary>A list of texts, stored as JSON.</summary>
    TextList = 7,

    /// <summary>A list of identifiers, stored as JSON.</summary>
    IdList = 8,

    /// <summary>A personal text, stored encrypted.</summary>
    Secret = 9,
}
