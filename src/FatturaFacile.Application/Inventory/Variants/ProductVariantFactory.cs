// <copyright file="ProductVariantFactory.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Inventory.Barcodes;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Inventory.Variants;

/// <summary>
/// Builds the variants of a parent product, one at a time or from the cartesian product of an attribute matrix (for example
/// size S and M with colour Red gives two variants). Variants inherit the catalogue data of the parent, get a deterministic SKU
/// and a descriptive name, and combinations that already exist are recognised (Laravel "GenerateProductVariantsAction").
/// </summary>
/// <param name="products">The product repository.</param>
/// <param name="translator">The translator.</param>
public sealed class ProductVariantFactory(IRepository<CatalogProduct> products, ITranslator translator)
{
    /// <summary>
    /// The maximum number of variants a matrix may generate.
    /// </summary>
    public const int MaxCombinations = 250;

    /// <summary>
    /// The code of the rule violation raised when a matrix generates too many variants.
    /// </summary>
    public const string TooManyCombinationsCode = "too_many_combinations";

    /// <summary>
    /// The code of the rule violation raised when a price modifier gives a negative price.
    /// </summary>
    public const string PriceModifierInvalidCode = "price_modifier_invalid";

    /// <summary>
    /// The code of the rule violation raised when no unique barcode can be generated.
    /// </summary>
    public const string BarcodeGenerationFailedCode = "barcode_generation_failed";

    /// <summary>
    /// The code of the rule violation raised when every generated barcode already exists.
    /// </summary>
    public const string BarcodeUniqueFailedCode = "barcode_unique_failed";

    private const int PriceDecimals = 4;
    private const int BarcodeAttempts = 20;
    private const int EanBodyDigits = 11;
    private const int SkuSuffixHashLength = 6;
    private const int PartFallbackLength = 4;
    private const int SequenceWidth = 3;
    private const string InternalEanPrefix = "2";

    /// <summary>
    /// The case-insensitive, order-independent identity of an attribute combination.
    /// </summary>
    /// <param name="attributes">The option attributes.</param>
    /// <returns>The signature.</returns>
    public static string Signature(IReadOnlyDictionary<string, string> attributes)
    {
        ArgumentNullException.ThrowIfNull(attributes);
        var normalized = new SortedDictionary<string, string>(StringComparer.Ordinal);
        foreach (var (name, value) in attributes)
        {
            normalized[name.Trim().ToLowerInvariant()] = value.Trim().ToLowerInvariant();
        }

        return string.Join('\u001F', normalized.Select(pair => pair.Key + "\u001E" + pair.Value));
    }

    /// <summary>
    /// The cartesian product of the attribute values, in the order the attributes and values were given.
    /// </summary>
    /// <param name="matrix">The attribute names with their values.</param>
    /// <returns>The combinations.</returns>
    /// <exception cref="FieldRuleViolationException">The matrix would generate more than <see cref="MaxCombinations"/> variants.</exception>
    public static IReadOnlyList<IReadOnlyDictionary<string, string>> Combinations(IReadOnlyList<KeyValuePair<string, IReadOnlyList<string>>> matrix)
    {
        ArgumentNullException.ThrowIfNull(matrix);
        long count = 1;
        foreach (var (_, values) in matrix)
        {
            count *= values.Count;
            if (count > MaxCombinations)
            {
                throw new FieldRuleViolationException(
                    TooManyCombinationsCode,
                    "attributes",
                    VariantMessages.TooManyCombinations((int)Math.Min(count, int.MaxValue), MaxCombinations),
                    new Dictionary<string, object?>(StringComparer.Ordinal) { ["count"] = count, ["max"] = MaxCombinations });
            }
        }

        var combinations = new List<Dictionary<string, string>> { new(StringComparer.Ordinal) };
        foreach (var (name, values) in matrix)
        {
            var next = new List<Dictionary<string, string>>(combinations.Count * values.Count);
            foreach (var combination in combinations)
            {
                foreach (var value in values)
                {
                    next.Add(new Dictionary<string, string>(combination, StringComparer.Ordinal) { [name] = value });
                }
            }

            combinations = next;
        }

        return [.. combinations.Cast<IReadOnlyDictionary<string, string>>()];
    }

    /// <summary>
    /// The name of a variant: "{Parent name} (Size: M, Color: Red)".
    /// </summary>
    /// <param name="parent">The parent product.</param>
    /// <param name="attributes">The option attributes.</param>
    /// <returns>The name, at most 255 characters.</returns>
    public static string NameFor(CatalogProduct parent, IReadOnlyDictionary<string, string> attributes)
    {
        ArgumentNullException.ThrowIfNull(parent);
        ArgumentNullException.ThrowIfNull(attributes);
        var described = string.Join(", ", attributes.Select(pair => pair.Key + ": " + pair.Value));
        var name = parent.Name + " (" + described + ")";
        return name.Length > CatalogProduct.NameMaxLength ? name[..CatalogProduct.NameMaxLength] : name;
    }

    /// <summary>
    /// The price of the parent with the optional fixed or percentage modifier applied.
    /// </summary>
    /// <param name="parent">The parent product.</param>
    /// <param name="modifier">The modifier.</param>
    /// <returns>The price, rounded to four decimals.</returns>
    /// <exception cref="FieldRuleViolationException">The modifier would make a negative price.</exception>
    public static decimal PriceFor(CatalogProduct parent, PriceModifier? modifier)
    {
        ArgumentNullException.ThrowIfNull(parent);
        var basePrice = parent.SalePrice;
        if (modifier?.Type is null)
        {
            return RoundPrice(basePrice);
        }

        var value = modifier.Value ?? 0m;
        var price = string.Equals(modifier.Type, PriceModifier.PercentType, StringComparison.Ordinal)
            ? basePrice * (1 + (value / 100m))
            : basePrice + value;
        return price < 0
            ? throw new FieldRuleViolationException(PriceModifierInvalidCode, "price_modifier", VariantMessages.PriceModifierInvalid)
            : RoundPrice(price);
    }

    /// <summary>
    /// Rounds a price to four decimals, half away from zero.
    /// </summary>
    /// <param name="price">The price.</param>
    /// <returns>The rounded price.</returns>
    public static decimal RoundPrice(decimal price) => Math.Round(price, PriceDecimals, MidpointRounding.AwayFromZero);

    /// <summary>
    /// Gets a parent product (a product that is not itself a variant).
    /// </summary>
    /// <param name="id">The product.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The parent.</returns>
    /// <exception cref="EntityNotFoundException">There is no such product, or it is a variant.</exception>
    public async Task<CatalogProduct> GetParentAsync(Guid id, CancellationToken cancellationToken)
    {
        var product = await products.GetByIdAsync(id, cancellationToken).ConfigureAwait(false);
        return product is { IsVariant: false } ? product : throw EntityNotFoundException.For(nameof(CatalogProduct), id);
    }

    /// <summary>
    /// Gets a variant.
    /// </summary>
    /// <param name="id">The variant.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The variant found.</returns>
    /// <exception cref="EntityNotFoundException">There is no such variant.</exception>
    public async Task<CatalogProduct> GetVariantAsync(Guid id, CancellationToken cancellationToken)
    {
        var product = await products.GetByIdAsync(id, cancellationToken).ConfigureAwait(false);
        return product is { IsVariant: true } ? product : throw EntityNotFoundException.For(nameof(CatalogProduct), id);
    }

    /// <summary>
    /// Lists the variants of a parent.
    /// </summary>
    /// <param name="parentId">The parent.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The variants, ordered by SKU.</returns>
    public async Task<IReadOnlyList<CatalogProduct>> VariantsOfAsync(Guid parentId, CancellationToken cancellationToken)
    {
        var variants = await products.ListAsync(p => p.IsVariant && p.ParentId == parentId, cancellationToken).ConfigureAwait(false);
        return [.. variants.OrderBy(v => v.Sku, StringComparer.Ordinal)];
    }

    /// <summary>
    /// Whether the parent already has a variant with exactly these attributes (names and values are compared case-insensitively).
    /// </summary>
    /// <param name="parentId">The parent whose variants are searched.</param>
    /// <param name="attributes">The option attributes to look for.</param>
    /// <param name="exceptVariantId">A variant that does not count (the one being updated).</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns><see langword="true"/> when another variant has the same attributes.</returns>
    public async Task<bool> CombinationExistsAsync(Guid parentId, IReadOnlyDictionary<string, string> attributes, Guid? exceptVariantId, CancellationToken cancellationToken)
    {
        var signature = Signature(attributes);
        var variants = await VariantsOfAsync(parentId, cancellationToken).ConfigureAwait(false);
        return variants.Any(v => v.Id != exceptVariantId && string.Equals(Signature(v.OptionAttributes), signature, StringComparison.Ordinal));
    }

    /// <summary>
    /// Builds a variant of a parent (it is not stored).
    /// </summary>
    /// <param name="parent">The parent product.</param>
    /// <param name="attributes">The option attributes.</param>
    /// <param name="options">How the variant is derived from the parent.</param>
    /// <param name="overrides">Values that replace the derived ones.</param>
    /// <param name="takenSkus">The SKUs given to variants built but not stored yet; the new SKU is added to it.</param>
    /// <param name="takenBarcodes">The barcodes given to variants built but not stored yet; a generated barcode is added to it.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The new variant.</returns>
    /// <exception cref="FieldRuleViolationException">The price modifier is invalid or no barcode can be generated.</exception>
    public Task<CatalogProduct> BuildAsync(
        CatalogProduct parent,
        IReadOnlyDictionary<string, string> attributes,
        VariantBuildOptions options,
        VariantOverrides? overrides,
        ISet<string> takenSkus,
        ISet<string> takenBarcodes,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(parent);
        ArgumentNullException.ThrowIfNull(attributes);
        ArgumentNullException.ThrowIfNull(options);
        ArgumentNullException.ThrowIfNull(takenSkus);
        ArgumentNullException.ThrowIfNull(takenBarcodes);
        return BuildCoreAsync(parent, attributes, options, overrides, takenSkus, takenBarcodes, cancellationToken);
    }

    /// <summary>
    /// "{PARENT_SKU}-{VALUE}-{VALUE}" in upper case without special characters; a numeric suffix keeps it unique.
    /// </summary>
    /// <param name="parent">The parent product.</param>
    /// <param name="attributes">The option attributes.</param>
    /// <param name="taken">The SKUs already given to variants that are not stored yet.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The SKU, at most 50 characters.</returns>
    public Task<string> SkuForAsync(CatalogProduct parent, IReadOnlyDictionary<string, string> attributes, ISet<string> taken, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(parent);
        ArgumentNullException.ThrowIfNull(attributes);
        ArgumentNullException.ThrowIfNull(taken);
        var parts = new List<string> { parent.Sku.ToUpperInvariant() };
        foreach (var value in attributes.Values)
        {
            var part = new string([.. Ascii(value).ToUpperInvariant().Where(c => c is (>= 'A' and <= 'Z') or (>= '0' and <= '9'))]);
            parts.Add(part.Length > 0 ? part : HashOf(value)[..PartFallbackLength]);
        }

        var sku = string.Join('-', parts);
        if (sku.Length > CatalogProduct.SkuMaxLength)
        {
            sku = sku[..(CatalogProduct.SkuMaxLength - SkuSuffixHashLength - 1)] + "-" + HashOf(sku)[..SkuSuffixHashLength];
        }

        return UniqueSkuAsync(sku, taken, cancellationToken);
    }

    private static string Ascii(string value)
    {
        var decomposed = value.Normalize(NormalizationForm.FormD);
        return new string([.. decomposed.Where(c => CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)]);
    }

    private static string HashOf(string value) =>
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(value)));

    private static string RandomDigits(int count)
    {
        var digits = new StringBuilder(count);
        for (var index = 0; index < count; index++)
        {
            _ = digits.Append((char)('0' + RandomNumberGenerator.GetInt32(10)));
        }

        return digits.ToString();
    }

    private async Task<CatalogProduct> BuildCoreAsync(
        CatalogProduct parent,
        IReadOnlyDictionary<string, string> attributes,
        VariantBuildOptions options,
        VariantOverrides? overrides,
        ISet<string> takenSkus,
        ISet<string> takenBarcodes,
        CancellationToken cancellationToken)
    {
        var sku = overrides?.Sku;
        if (string.IsNullOrEmpty(sku))
        {
            sku = options.AutoGenerateSku
                ? await SkuForAsync(parent, attributes, takenSkus, cancellationToken).ConfigureAwait(false)
                : await SequentialSkuAsync(parent, options.Sequence, takenSkus, cancellationToken).ConfigureAwait(false);
        }

        _ = takenSkus.Add(sku);

        var barcode = overrides?.Barcode;
        if (string.IsNullOrEmpty(barcode) && options.GenerateBarcode)
        {
            barcode = await GenerateBarcodeAsync(options.BarcodeType, sku, takenBarcodes, cancellationToken).ConfigureAwait(false);
        }

        var price = overrides?.Price is { } given ? RoundPrice(given) : PriceFor(parent, options.PriceModifier);
        var variant = CatalogProduct.CreateVariant(parent, sku, NameFor(parent, attributes), price, attributes, options.DiscontinueOnZeroStock);
        variant.SetBarcode(barcode);
        variant.SetActive(overrides?.IsActive ?? true);
        var minimum = overrides?.MinStock ?? options.MinStock;
        if (minimum is not null)
        {
            variant.SetMinStock(minimum);
        }

        return variant;
    }

    private async Task<string> UniqueSkuAsync(string baseSku, ISet<string> taken, CancellationToken cancellationToken)
    {
        var sku = baseSku;
        var suffix = 1;
        while (taken.Contains(sku) || await products.AnyAsync(p => p.Sku == sku, cancellationToken).ConfigureAwait(false))
        {
            suffix++;
            var tail = "-" + suffix.ToString(CultureInfo.InvariantCulture);
            sku = baseSku[..Math.Min(baseSku.Length, CatalogProduct.SkuMaxLength - tail.Length)] + tail;
        }

        return sku;
    }

    private async Task<string> SequentialSkuAsync(CatalogProduct parent, int sequence, ISet<string> taken, CancellationToken cancellationToken)
    {
        var number = Math.Max(sequence, 1);
        string sku;
        do
        {
            sku = parent.Sku.ToUpperInvariant() + "-" + number.ToString(CultureInfo.InvariantCulture).PadLeft(SequenceWidth, '0');
            number++;
        }
        while (taken.Contains(sku) || await products.AnyAsync(p => p.Sku == sku, cancellationToken).ConfigureAwait(false));

        return sku;
    }

    private async Task<string> GenerateBarcodeAsync(BarcodeType type, string sku, ISet<string> taken, CancellationToken cancellationToken)
    {
        for (var attempt = 0; attempt < BarcodeAttempts; attempt++)
        {
            var candidate = await NormalizeCandidateAsync(type, sku, cancellationToken).ConfigureAwait(false);
            if (!taken.Contains(candidate) && !await products.AnyAsync(p => p.Barcode == candidate, cancellationToken).ConfigureAwait(false))
            {
                _ = taken.Add(candidate);
                return candidate;
            }

            if (type != BarcodeType.Ean13)
            {
                break;
            }
        }

        throw new FieldRuleViolationException(BarcodeUniqueFailedCode, "barcode", VariantMessages.BarcodeGenerationFailed);
    }

    private async Task<string> NormalizeCandidateAsync(BarcodeType type, string sku, CancellationToken cancellationToken)
    {
        try
        {
            // EAN-13 codes use the GS1 restricted-circulation prefix "2" (internal use) with a random body and a check digit;
            // Code 128 encodes the SKU itself.
            return BarcodeService.Normalize(type, type == BarcodeType.Ean13 ? InternalEanPrefix + RandomDigits(EanBodyDigits) : sku);
        }
        catch (BarcodeGenerationException failure)
        {
            var message = await translator.TranslateAsync(BarcodeFailure.TranslationPrefix + failure.Reason, locale: null, parameters: null, cancellationToken).ConfigureAwait(false)
                ?? failure.Message;
            throw new FieldRuleViolationException(BarcodeGenerationFailedCode, "barcode", message);
        }
    }
}
