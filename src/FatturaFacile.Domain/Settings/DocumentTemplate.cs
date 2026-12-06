// <copyright file="DocumentTemplate.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.RegularExpressions;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Settings;

/// <summary>
/// Branding of the PDF documents of a tenant for one document type (Laravel "document_templates"). Values are data:
/// documents escape them and no user text is compiled as a template.
/// </summary>
/// <param name="documentType">One of <see cref="DocumentTemplateTypes.All"/>.</param>
/// <exception cref="ArgumentOutOfRangeException"><paramref name="documentType"/> is not a supported type.</exception>
public sealed partial class DocumentTemplate(string documentType) : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// The maximum length of the footer text.
    /// </summary>
    public const int FooterMaxLength = 500;

    /// <summary>
    /// Gets the owning tenant.
    /// </summary>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the document type the template brands.
    /// </summary>
    public string DocumentType { get; } = DocumentTemplateTypes.IsValid(documentType)
        ? documentType
        : throw new ArgumentOutOfRangeException(nameof(documentType), documentType, "The document type is not supported.");

    /// <summary>
    /// Gets the logo as a "data:" URI, or <see langword="null"/>.
    /// </summary>
    public string? LogoDataUri { get; private set; }

    /// <summary>
    /// Gets the primary colour ("#rrggbb"), or <see langword="null"/>.
    /// </summary>
    public string? PrimaryColor { get; private set; }

    /// <summary>
    /// Gets the secondary colour ("#rrggbb"), or <see langword="null"/>.
    /// </summary>
    public string? SecondaryColor { get; private set; }

    /// <summary>
    /// Gets the footer text, without markup.
    /// </summary>
    public string? FooterText { get; private set; }

    [GeneratedRegex("^#[0-9a-fA-F]{6}$", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 1000)]
    private static partial Regex HexColorPattern { get; }

    [GeneratedRegex("<[^>]*>", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 1000)]
    private static partial Regex MarkupPattern { get; }

    /// <summary>
    /// Determines whether a text is a "#rrggbb" colour.
    /// </summary>
    /// <param name="value">The text.</param>
    /// <returns><see langword="true"/> for a six-digit hexadecimal colour.</returns>
    public static bool IsHexColor(string? value) => value is not null && HexColorPattern.IsMatch(value);

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Sets the primary colour.
    /// </summary>
    /// <param name="color">A "#rrggbb" colour, or <see langword="null"/> to clear it.</param>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="color"/> is not a hexadecimal colour.</exception>
    public void ChangePrimaryColor(string? color) => PrimaryColor = EnsureColor(color);

    /// <summary>
    /// Sets the secondary colour.
    /// </summary>
    /// <param name="color">A "#rrggbb" colour, or <see langword="null"/> to clear it.</param>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="color"/> is not a hexadecimal colour.</exception>
    public void ChangeSecondaryColor(string? color) => SecondaryColor = EnsureColor(color);

    /// <summary>
    /// Sets the footer text: markup is stripped and the text trimmed (Laravel "trim(strip_tags())").
    /// </summary>
    /// <param name="text">The text, or <see langword="null"/> to clear it.</param>
    /// <exception cref="ArgumentOutOfRangeException">The text is longer than <see cref="FooterMaxLength"/>.</exception>
    public void ChangeFooterText(string? text)
    {
        if (text is null)
        {
            FooterText = null;
            return;
        }

        if (text.Length > FooterMaxLength)
        {
            throw new ArgumentOutOfRangeException(nameof(text), text.Length, "The footer text is too long.");
        }

        FooterText = MarkupPattern.Replace(text, string.Empty).Trim();
    }

    /// <summary>
    /// Sets the logo from a base64 image.
    /// </summary>
    /// <param name="base64">The base64 text of a PNG or JPEG, or <see langword="null"/> to clear the logo.</param>
    /// <exception cref="ArgumentException"><paramref name="base64"/> is not a valid logo, see <see cref="DocumentLogo"/>.</exception>
    public void ChangeLogo(string? base64)
    {
        if (base64 is null)
        {
            LogoDataUri = null;
            return;
        }

        LogoDataUri = DocumentLogo.TryCreateDataUri(base64, out var dataUri)
            ? dataUri
            : throw new ArgumentException("The logo must be a PNG or JPEG image of at most 512 KB.", nameof(base64));
    }

    private static string? EnsureColor(string? color) =>
        color is null || IsHexColor(color)
            ? color
            : throw new ArgumentOutOfRangeException(nameof(color), color, "The colour must be a #rrggbb value.");
}
