<?php

declare(strict_types=1);

namespace Modules\Wms\Scanning\Gs1;

/**
 * The GS1 application identifiers (AI) the warehouse reads, with their data format. An AI is either fixed length (no
 * separator follows its value) or variable length (its value ends at the FNC1 / ASCII 29 group separator or at the end of
 * the string). Measure AIs (310n-369n) carry the position of the decimal point in their last digit.
 */
final class Gs1Catalog
{
    public const string GROUP_SEPARATOR = "\x1D";

    /** Roles of the company-internal AIs (90-99) in the warehouse. */
    public const array INTERNAL_ROLES = ['90' => 'internal_sku', '91' => 'location', '92' => 'internal_sku', '93' => 'location'];

    /** GS1 Italy prefix of the pharmaceutical GTINs: EAN-13 "380" + AIC, GTIN-14 "0380" + AIC (AI 01 of the pack DataMatrix). */
    public const string PHARMA_GTIN_PREFIX = '380';

    /**
     * kind: numeric | alnum | date | measure. length: exact digits for a fixed AI; max: longest value of a variable AI.
     *
     * @var array<string, array{kind: string, length: ?int, max: int, key: string, unit: ?string}>|null
     */
    private static ?array $definitions = null;

    /**
     * @return array<string, array{kind: string, length: ?int, max: int, key: string, unit: ?string}>
     */
    public static function all(): array
    {
        if (self::$definitions !== null) {
            return self::$definitions;
        }

        $definitions = [
            '00' => ['kind' => 'numeric', 'length' => 18, 'max' => 18, 'key' => 'sscc', 'unit' => null],
            '01' => ['kind' => 'numeric', 'length' => 14, 'max' => 14, 'key' => 'gtin', 'unit' => null],
            '02' => ['kind' => 'numeric', 'length' => 14, 'max' => 14, 'key' => 'content_gtin', 'unit' => null],
            '10' => ['kind' => 'alnum', 'length' => null, 'max' => 20, 'key' => 'lot', 'unit' => null],
            '11' => ['kind' => 'date', 'length' => 6, 'max' => 6, 'key' => 'production_date', 'unit' => null],
            '13' => ['kind' => 'date', 'length' => 6, 'max' => 6, 'key' => 'packaging_date', 'unit' => null],
            '15' => ['kind' => 'date', 'length' => 6, 'max' => 6, 'key' => 'best_before_date', 'unit' => null],
            '16' => ['kind' => 'date', 'length' => 6, 'max' => 6, 'key' => 'sell_by_date', 'unit' => null],
            '17' => ['kind' => 'date', 'length' => 6, 'max' => 6, 'key' => 'expiry_date', 'unit' => null],
            '20' => ['kind' => 'numeric', 'length' => 2, 'max' => 2, 'key' => 'variant', 'unit' => null],
            '21' => ['kind' => 'alnum', 'length' => null, 'max' => 20, 'key' => 'serial', 'unit' => null],
            '30' => ['kind' => 'numeric', 'length' => null, 'max' => 8, 'key' => 'count', 'unit' => null],
            '37' => ['kind' => 'numeric', 'length' => null, 'max' => 8, 'key' => 'count', 'unit' => null],
            '240' => ['kind' => 'alnum', 'length' => null, 'max' => 30, 'key' => 'additional_id', 'unit' => null],
            '241' => ['kind' => 'alnum', 'length' => null, 'max' => 30, 'key' => 'customer_part_number', 'unit' => null],
            '400' => ['kind' => 'alnum', 'length' => null, 'max' => 30, 'key' => 'customer_po', 'unit' => null],
            '410' => ['kind' => 'numeric', 'length' => 13, 'max' => 13, 'key' => 'ship_to_gln', 'unit' => null],
            '414' => ['kind' => 'numeric', 'length' => 13, 'max' => 13, 'key' => 'location_gln', 'unit' => null],
            '415' => ['kind' => 'numeric', 'length' => 13, 'max' => 13, 'key' => 'pay_to_gln', 'unit' => null],
            '420' => ['kind' => 'alnum', 'length' => null, 'max' => 20, 'key' => 'ship_to_postal', 'unit' => null],
            '8003' => ['kind' => 'alnum', 'length' => null, 'max' => 30, 'key' => 'asset_id', 'unit' => null],
            '8004' => ['kind' => 'alnum', 'length' => null, 'max' => 30, 'key' => 'asset_id', 'unit' => null],
            '8005' => ['kind' => 'numeric', 'length' => 6, 'max' => 6, 'key' => 'price_per_unit', 'unit' => null],
        ];

        // Measures: AI = family (3 digits) + decimal position n (0-5), value of 6 digits.
        $measures = [
            '310' => ['net_weight_kg', 'kg'], '311' => ['length_m', 'm'], '312' => ['width_m', 'm'], '313' => ['height_m', 'm'],
            '314' => ['area_m2', 'm2'], '315' => ['net_volume_l', 'l'], '316' => ['net_volume_m3', 'm3'],
            '320' => ['net_weight_lb', 'lb'], '330' => ['gross_weight_kg', 'kg'], '331' => ['length_m_logistic', 'm'],
            '332' => ['width_m_logistic', 'm'], '333' => ['height_m_logistic', 'm'], '334' => ['area_m2_logistic', 'm2'],
            '335' => ['gross_volume_l', 'l'], '336' => ['gross_volume_m3', 'm3'], '340' => ['gross_weight_lb', 'lb'],
        ];

        foreach ($measures as $family => [$key, $unit]) {
            for ($decimals = 0; $decimals <= 5; $decimals++) {
                $definitions[$family.$decimals] = ['kind' => 'measure', 'length' => 6, 'max' => 6, 'key' => $key, 'unit' => $unit];
            }
        }

        // Company internal AIs: 90 is X..30, 91-99 are X..90.
        for ($ai = 90; $ai <= 99; $ai++) {
            $definitions[(string) $ai] = ['kind' => 'alnum', 'length' => null, 'max' => $ai === 90 ? 30 : 90, 'key' => 'internal_'.$ai, 'unit' => null];
        }

        return self::$definitions = $definitions;
    }

    /**
     * The definition of an AI code ("01", "3103"), or null when the warehouse does not know it.
     *
     * @return array{kind: string, length: ?int, max: int, key: string, unit: ?string}|null
     */
    public static function find(string $ai): ?array
    {
        return self::all()[$ai] ?? null;
    }

    /**
     * The longest known AI at the start of the string (4, 3 then 2 digits), or null.
     */
    public static function matchPrefix(string $text): ?string
    {
        foreach ([4, 3, 2] as $length) {
            $candidate = substr($text, 0, $length);

            if (strlen($candidate) === $length && isset(self::all()[$candidate])) {
                return $candidate;
            }
        }

        return null;
    }

    /**
     * Translation key of the label of an AI: measure AIs share the key of their family (3103 reads as 310).
     */
    public static function labelKey(string $ai): string
    {
        return 'wms_scanning.ai.'.(strlen($ai) === 4 && str_starts_with($ai, '3') ? substr($ai, 0, 3) : $ai);
    }

    /**
     * Number of decimals of a measure AI (its last digit).
     */
    public static function decimals(string $ai): int
    {
        return (int) substr($ai, -1);
    }
}
