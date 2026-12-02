<?php

declare(strict_types=1);

namespace Modules\SupplierCatalog\Application\Parsing;

use Generator;
use Modules\SupplierCatalog\Domain\Enums\DiscountRuleType;
use Modules\SupplierCatalog\Domain\Services\TextNormalizer;

/**
 * METEL discount family file ("Tracciato Famiglie di Sconto"): family code, description, up to three cascading discounts and the start
 * date. Positional by default
 *
 *   brand code 3 · family 10 · description 40 · discount 1 6 · discount 2 6 · discount 3 6 · valid from 8
 *
 * or delimited with the same field order; `options.layout` replaces the positional layout. A discount written without separator carries
 * two implied decimals ("1250" is 12.50 %). The rule code is "BRAND:FAMILY" when the record names a brand (the same family code is reused by
 * different brands), the bare family code otherwise. Header lines (no numeric discount) are ignored.
 */
final class MetelDiscountParser
{
    /**
     * @var list<array{0: string, 1: int}>
     */
    public const array DEFAULT_LAYOUT = [
        ['brand_code', 3], ['family', 10], ['description', 40], ['discount_1', 6], ['discount_2', 6], ['discount_3', 6], ['valid_from', 8],
    ];

    /**
     * @return Generator<int, array{rule_type: string, code: string, description: string|null, discount_1: float, discount_2: float, discount_3: float, valid_from: string|null}>
     */
    public function parse(string $path, ParseContext $context): Generator
    {
        $layout = self::DEFAULT_LAYOUT;
        $custom = $context->option('layout');

        if (is_array($custom) && $custom !== []) {
            $layout = [];

            foreach ($custom as $field) {
                if (is_array($field) && isset($field[0], $field[1])) {
                    $layout[] = [(string) $field[0], max(1, (int) $field[1])];
                }
            }
        }

        $names = array_map(static fn (array $field): string => $field[0], $layout);
        $delimiter = null;
        $detected = false;

        foreach (LineReader::lines($path, $context->charset) as $number => $line) {
            if (! $detected) {
                $delimiter = TextRecord::delimiter($line, 3);
                $detected = true;
            }

            $fields = $delimiter === null ? TextRecord::fixed($line, $layout) : TextRecord::delimited($line, $delimiter, $names);
            $family = TextNormalizer::text($fields['family'] ?? '', 40);
            $first = TextRecord::number($fields['discount_1'] ?? '', 2);

            if ($family === null || $first === null) {
                if ($number > 1) {
                    $context->error($number, 'invalid_discount_record');
                }

                continue;
            }

            $discounts = [$first, TextRecord::number($fields['discount_2'] ?? '', 2) ?? 0.0, TextRecord::number($fields['discount_3'] ?? '', 2) ?? 0.0];

            if (max($discounts) > 100.0 || min($discounts) < 0.0) {
                $context->error($number, 'discount_out_of_range');

                continue;
            }

            $brand = TextNormalizer::text($fields['brand_code'] ?? '', 20);

            yield $number => [
                'rule_type' => DiscountRuleType::FAMILY->value,
                'code' => $brand === null ? $family : $brand.':'.$family,
                'description' => TextNormalizer::text($fields['description'] ?? '', 255),
                'discount_1' => $discounts[0],
                'discount_2' => $discounts[1],
                'discount_3' => $discounts[2],
                'valid_from' => TextNormalizer::date($fields['valid_from'] ?? ''),
            ];
        }
    }
}
