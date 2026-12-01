<?php

declare(strict_types=1);

namespace Modules\SupplierCatalog\Application\Parsing;

use Generator;
use Modules\SupplierCatalog\Domain\Services\TextNormalizer;
use Modules\SupplierCatalog\Domain\Values\CatalogRecord;

/**
 * Italian METEL price list (listino): one header record and one detail record per article, positional (fixed width) or delimited with the
 * same field order. The default positional layout is
 *
 *   brand code 3 · product code 20 · EAN 13 · description 40 · unit 2 · minimum order quantity 7 · price multiplier 4 · list price 12 ·
 *   discount family 10 · status 1 · lead time 3
 *
 * and can be replaced per upload with `options.layout` = [["brand_code", 3], ...]. A price written without decimal separator carries
 * `options.price_decimals` (default 2) implied decimals. The multiplier (1, 10, 100, 1000) is the number of articles the price refers to.
 * A line whose price is not a number is a header or footer record and is ignored.
 */
final class MetelParser implements CatalogParser
{
    /**
     * @var list<array{0: string, 1: int}>
     */
    public const array DEFAULT_LAYOUT = [
        ['brand_code', 3], ['product_code', 20], ['ean', 13], ['description', 40], ['unit', 2], ['moq', 7],
        ['multiplier', 4], ['list_price', 12], ['discount_family', 10], ['status', 1], ['lead_time', 3],
    ];

    public function parse(string $path, ParseContext $context): Generator
    {
        $layout = $this->layout($context);
        $names = array_map(static fn (array $field): string => $field[0], $layout);
        $decimals = (int) $context->option('price_decimals', 2);
        $delimiter = null;
        $detected = false;

        foreach (LineReader::lines($path, $context->charset) as $number => $line) {
            if (! $detected) {
                $delimiter = TextRecord::delimiter($line, 5);
                $detected = true;
            }

            $fields = $delimiter === null ? TextRecord::fixed($line, $layout) : TextRecord::delimited($line, $delimiter, $names);
            $price = TextRecord::number($fields['list_price'] ?? '', $decimals);

            if ($price === null) {
                if ($number > 2) {
                    $context->error($number, 'invalid_price');
                }

                continue;
            }

            $code = TextNormalizer::text($fields['product_code'] ?? '', 80);

            if ($code === null) {
                $context->error($number, 'missing_product_code');

                continue;
            }

            $brand = TextNormalizer::text($fields['brand_code'] ?? '', 120);

            yield new CatalogRecord(
                $brand === null ? $code : substr($brand.'-'.$code, 0, 80),
                array_filter([
                    'manufacturer_code' => $code,
                    'manufacturer_name' => $brand,
                    'ean_gtin' => TextNormalizer::text($fields['ean'] ?? ''),
                    'short_description' => TextNormalizer::text($fields['description'] ?? '', 500),
                    'unit_of_measure' => TextNormalizer::unit($fields['unit'] ?? ''),
                    'moq' => TextRecord::number($fields['moq'] ?? '', 0),
                    'price_unit_multiplier' => TextNormalizer::priceUnit($fields['multiplier'] ?? 1),
                    'list_price' => $price,
                    'discount_family_code' => TextNormalizer::text($fields['discount_family'] ?? '', 40),
                    'availability_status' => $this->status($fields['status'] ?? ''),
                    'lead_time_days' => isset($fields['lead_time']) && ctype_digit($fields['lead_time']) ? (int) $fields['lead_time'] : null,
                    'currency' => $context->currency,
                    'raw_attributes' => $brand === null ? null : ['brand_code' => $brand],
                ], static fn (mixed $value): bool => $value !== null),
                false,
                $number,
            );
        }
    }

    /**
     * @return list<array{0: string, 1: int}>
     */
    private function layout(ParseContext $context): array
    {
        $custom = $context->option('layout');

        if (! is_array($custom) || $custom === []) {
            return self::DEFAULT_LAYOUT;
        }

        $layout = [];

        foreach ($custom as $field) {
            if (is_array($field) && isset($field[0], $field[1])) {
                $layout[] = [(string) $field[0], max(1, (int) $field[1])];
            }
        }

        return $layout === [] ? self::DEFAULT_LAYOUT : $layout;
    }

    private function status(string $code): string
    {
        return match (strtoupper(trim($code))) {
            'F', 'X', 'D' => 'discontinued',
            'S', 'W' => 'suspended',
            'N' => 'new',
            default => 'available',
        };
    }
}
