<?php

declare(strict_types=1);

namespace Modules\SupplierCatalog\Application\Parsing;

use Generator;
use Modules\SupplierCatalog\Domain\Services\TextNormalizer;
use Modules\SupplierCatalog\Domain\Values\CatalogRecord;

/**
 * DATANORM 4.0 and 5.0 price lists of the German-speaking trade, read line by line (a record per line, fields separated by ';').
 *
 *  V  header: the currency of the list
 *  A / B  article master (flag N new, A change, L delete): [1] flag [2] article number [3] text key [4] short text 1 [5] short text 2
 *         [6] price indicator [7] price unit [8] price [9] discount group [10] main product group [11] long text key [12] unit [13] EAN [14] match code
 *  T  long text lines of an article (consecutive lines of one article are one text): [2] article number, [4..] text
 *  P  price record: [2] article number [3] price indicator [4] price unit [5] price [6] discount group [7] valid from (ddmmyy or ddmmyyyy)
 *  W / G / S  merchandise groups and their hierarchy: [2] code, [3] parent code (S) or name, [4] name; kept in the import summary
 *  Z  media link: [2] article number [3] type [4] path or URL (images and documents)
 *
 * Price unit code 0 = 1, 1 = 10, 2 = 100, 3 = 1000 articles per price. A price written without decimal separator has `options.price_decimals`
 * (default 2) implied decimals. Price indicator `options.net_indicator` (default 1) marks a net price (no discount group applies), every other
 * value a gross list price. `options.datanorm_columns` replaces the column indexes of the A / B record (e.g. {"ean": 15}). Text is read in the
 * charset of the file (CP850 unless it is valid UTF-8).
 */
final class DatanormParser implements CatalogParser
{
    private const array UNITS = [0 => 1, 1 => 10, 2 => 100, 3 => 1000];

    /**
     * @var array<string, int>
     */
    private const array COLUMNS = [
        'flag' => 1, 'sku' => 2, 'short_1' => 4, 'short_2' => 5, 'price_indicator' => 6, 'price_unit' => 7, 'price' => 8,
        'discount_group' => 9, 'product_group' => 10, 'unit' => 12, 'ean' => 13, 'match_code' => 14, 'manufacturer_code' => -1,
    ];

    public function __construct(private readonly int $version = 4) {}

    public function parse(string $path, ParseContext $context): Generator
    {
        $columns = array_merge(self::COLUMNS, array_map('intval', (array) $context->option('datanorm_columns', [])));
        $decimals = (int) $context->option('price_decimals', 2);
        $netIndicator = (string) $context->option('net_indicator', '1');
        $pending = null;

        foreach (LineReader::lines($path, $context->charset) as $number => $line) {
            $cells = array_map('trim', str_getcsv($line, ';', '"', ''));
            $type = strtoupper(substr($cells[0], 0, 1));

            if ($pending !== null && ($type !== $pending['type'] || ($cells[2] ?? '') !== $pending['sku'])) {
                yield $this->flush($pending);
                $pending = null;
            }

            switch ($type) {
                case 'V':
                    if (preg_match('/\b(EUR|CHF|USD|GBP)\b/', strtoupper($line), $currency) === 1) {
                        $context->currency = $currency[1];
                    }

                    break;

                case 'A':
                case 'B':
                    $record = $this->article($cells, $columns, $decimals, $netIndicator, $number, $context);

                    if ($record !== null) {
                        yield $record;
                    }

                    break;

                case 'T':
                    $sku = $cells[2] ?? '';

                    if ($sku === '') {
                        break;
                    }

                    $text = trim(implode(' ', array_filter(array_slice($cells, 4), static fn (string $part): bool => $part !== '')));
                    $pending ??= ['type' => 'T', 'sku' => $sku, 'lines' => [], 'line' => $number];
                    $pending['lines'][] = $text;

                    break;

                case 'Z':
                    $sku = $cells[2] ?? '';
                    $target = $cells[4] ?? '';

                    if ($sku === '' || $target === '') {
                        break;
                    }

                    $pending ??= ['type' => 'Z', 'sku' => $sku, 'lines' => [], 'line' => $number];
                    $pending['lines'][] = $target;

                    break;

                case 'P':
                    $record = $this->price($cells, $decimals, $netIndicator, $number, $context);

                    if ($record !== null) {
                        yield $record;
                    }

                    break;

                case 'W':
                case 'G':
                case 'S':
                    $this->group($type, $cells, $context);

                    break;

                default:
                    break;
            }
        }

        if ($pending !== null) {
            yield $this->flush($pending);
        }
    }

    /**
     * @param  list<string>  $cells
     * @param  array<string, int>  $columns
     */
    private function article(array $cells, array $columns, int $decimals, string $netIndicator, int $line, ParseContext $context): ?CatalogRecord
    {
        $get = static fn (string $name): string => $columns[$name] >= 0 ? ($cells[$columns[$name]] ?? '') : '';
        $sku = TextNormalizer::text($get('sku'), 80);

        if ($sku === null) {
            $context->error($line, 'missing_article_number');

            return null;
        }

        if (strtoupper($get('flag')) === 'L') {
            return new CatalogRecord($sku, ['availability_status' => 'discontinued'], true, $line);
        }

        $price = TextRecord::number($get('price'), $decimals);

        if ($price === null) {
            $context->error($line, 'invalid_price');

            return null;
        }

        $description = TextNormalizer::text($get('short_1').' '.$get('short_2'), 500);
        $matchCode = TextNormalizer::text($get('match_code'), 60);

        return new CatalogRecord($sku, array_filter([
            'short_description' => $description,
            'manufacturer_code' => TextNormalizer::text($get('manufacturer_code'), 80),
            'ean_gtin' => TextNormalizer::text($get('ean')),
            'unit_of_measure' => TextNormalizer::unit($get('unit')),
            'list_price' => $price,
            'is_net_price' => $get('price_indicator') === $netIndicator,
            'price_unit_multiplier' => self::UNITS[(int) $get('price_unit')] ?? 1,
            'discount_family_code' => TextNormalizer::text($get('discount_group'), 40),
            'merchandise_group_code' => TextNormalizer::text($get('product_group'), 40),
            'currency' => $context->currency,
            'raw_attributes' => array_filter(['datanorm_version' => $this->version, 'match_code' => $matchCode], static fn (mixed $value): bool => $value !== null),
        ], static fn (mixed $value): bool => $value !== null && $value !== ''), false, $line);
    }

    /**
     * @param  list<string>  $cells
     */
    private function price(array $cells, int $decimals, string $netIndicator, int $line, ParseContext $context): ?CatalogRecord
    {
        $sku = TextNormalizer::text($cells[2] ?? '', 80);
        $price = TextRecord::number($cells[5] ?? '', $decimals);

        if ($sku === null || $price === null) {
            $context->error($line, 'invalid_price_record');

            return null;
        }

        return new CatalogRecord($sku, array_filter([
            'list_price' => $price,
            'is_net_price' => ($cells[3] ?? '') === $netIndicator,
            'price_unit_multiplier' => self::UNITS[(int) ($cells[4] ?? 0)] ?? 1,
            'discount_family_code' => TextNormalizer::text($cells[6] ?? '', 40),
            'valid_from' => $this->date($cells[7] ?? ''),
            'currency' => $context->currency,
        ], static fn (mixed $value): bool => $value !== null), true, $line);
    }

    /**
     * @param  array{type: string, sku: string, lines: list<string>, line: int}  $pending
     */
    private function flush(array $pending): CatalogRecord
    {
        if ($pending['type'] === 'T') {
            return new CatalogRecord($pending['sku'], ['long_description' => implode("\n", array_filter($pending['lines'], static fn (string $line): bool => $line !== ''))], true, $pending['line']);
        }

        $images = [];
        $documents = [];

        foreach ($pending['lines'] as $target) {
            if (preg_match('/\.(jpe?g|png|gif|webp|tiff?|bmp)(\?.*)?$/i', $target) === 1) {
                $images[] = $target;
            } else {
                $documents[] = $target;
            }
        }

        return new CatalogRecord($pending['sku'], array_filter(['image_urls' => $images ?: null, 'datasheet_urls' => $documents ?: null]), true, $pending['line']);
    }

    /**
     * @param  list<string>  $cells
     */
    private function group(string $type, array $cells, ParseContext $context): void
    {
        $code = TextNormalizer::text($cells[2] ?? '', 40);

        if ($code === null) {
            return;
        }

        $groups = $context->learned['merchandise_groups'] ?? [];

        if (count($groups) >= 5000) {
            return;
        }

        $groups[$code] = ['name' => TextNormalizer::text($type === 'S' ? ($cells[4] ?? '') : ($cells[3] ?? ''), 120), 'parent' => $type === 'S' ? TextNormalizer::text($cells[3] ?? '', 40) : null];
        $context->learned['merchandise_groups'] = $groups;
    }

    private function date(string $value): ?string
    {
        $value = trim($value);

        if (strlen($value) === 6 && ctype_digit($value)) {
            $value = substr($value, 0, 4).'20'.substr($value, 4, 2);
        }

        return TextNormalizer::date($value);
    }
}
