// <copyright file="VariantMessages.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;

namespace FatturaFacile.Application.Inventory.Variants;

/// <summary>
/// The English texts of the validation failures of the variant requests (Laravel "inventory.*"); rule violations raised by
/// handlers carry a code that has a translation "problems.{code}" as well.
/// </summary>
internal static class VariantMessages
{
    /// <summary>
    /// The attribute names must be non-empty texts of at most 50 characters.
    /// </summary>
    public const string AttributeNameInvalid = "Attribute names must be non-empty texts of at most 50 characters.";

    /// <summary>
    /// At least one attribute is required.
    /// </summary>
    public const string AttributesRequired = "At least one attribute is required.";

    /// <summary>
    /// The variant already exists.
    /// </summary>
    public const string DuplicateCombination = "A variant with the same attributes already exists for this product.";

    /// <summary>
    /// The variant is referenced and cannot be deleted.
    /// </summary>
    public const string VariantHasReferences = "The variant is referenced by stock movements or documents and cannot be deleted.";

    /// <summary>
    /// The price modifier gives a negative price.
    /// </summary>
    public const string PriceModifierInvalid = "The price modifier would make a negative price.";

    /// <summary>
    /// A unique barcode could not be generated.
    /// </summary>
    public const string BarcodeGenerationFailed = "A unique barcode could not be generated.";

    /// <summary>
    /// The text for an attribute value that is not valid.
    /// </summary>
    /// <param name="attribute">The attribute name.</param>
    /// <returns>The message.</returns>
    public static string AttributeValueInvalid(string attribute) =>
        $"The value of attribute \"{attribute}\" must be a non-empty text of at most 100 characters.";

    /// <summary>
    /// The text for too many attributes.
    /// </summary>
    /// <param name="maximum">The maximum.</param>
    /// <returns>The message.</returns>
    public static string AttributesMax(int maximum) =>
        "A variant can combine at most " + maximum.ToString(CultureInfo.InvariantCulture) + " attributes.";

    /// <summary>
    /// The text for a repeated attribute value.
    /// </summary>
    /// <param name="attribute">The attribute name.</param>
    /// <returns>The message.</returns>
    public static string AttributeValuesDuplicated(string attribute) =>
        $"Attribute \"{attribute}\" lists the same value more than once.";

    /// <summary>
    /// The text for a matrix that generates too many variants.
    /// </summary>
    /// <param name="count">The number of variants.</param>
    /// <param name="maximum">The maximum.</param>
    /// <returns>The message.</returns>
    public static string TooManyCombinations(int count, int maximum) =>
        "The matrix would generate " + count.ToString(CultureInfo.InvariantCulture) + " variants; the maximum is " + maximum.ToString(CultureInfo.InvariantCulture) + ".";
}
