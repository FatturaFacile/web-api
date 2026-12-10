// <copyright file="BarcodeFailure.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Inventory.Barcodes;

/// <summary>
/// The reasons a barcode cannot be generated; each one has a translation "labels.errors.barcode.{reason}".
/// </summary>
public static class BarcodeFailure
{
    /// <summary>
    /// There is no value to encode.
    /// </summary>
    public const string EmptyValue = "empty_value";

    /// <summary>
    /// The value contains characters the symbology cannot encode.
    /// </summary>
    public const string InvalidCharacters = "invalid_characters";

    /// <summary>
    /// The value has a length the symbology does not allow.
    /// </summary>
    public const string InvalidLength = "invalid_length";

    /// <summary>
    /// The check digit of the value is wrong.
    /// </summary>
    public const string InvalidChecksum = "invalid_checksum";

    /// <summary>
    /// The barcode type is not supported.
    /// </summary>
    public const string UnsupportedType = "unsupported_type";

    /// <summary>
    /// The output format is not supported.
    /// </summary>
    public const string UnsupportedFormat = "unsupported_format";

    /// <summary>
    /// The symbol could not be rendered.
    /// </summary>
    public const string RenderingFailed = "rendering_failed";

    /// <summary>
    /// The prefix of the translation keys of the reasons.
    /// </summary>
    public const string TranslationPrefix = "labels.errors.barcode.";
}
