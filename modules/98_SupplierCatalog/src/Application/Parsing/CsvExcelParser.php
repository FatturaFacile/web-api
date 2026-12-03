<?php

declare(strict_types=1);

namespace Modules\SupplierCatalog\Application\Parsing;

use DateTimeInterface;
use Generator;
use Illuminate\Support\Str;
use Modules\SupplierCatalog\Domain\Exceptions\SupplierCatalogException;
use Modules\SupplierCatalog\Domain\Services\TextNormalizer;
use Modules\SupplierCatalog\Domain\Values\CatalogRecord;
use OpenSpout\Reader\XLSX\Reader as XlsxReader;

/**
 * Column mapped price lists: CSV (delimiter detected, quoted multi-line cells, legacy charsets) and XLSX (read row by row with OpenSpout,
 * first sheet or `options.sheet`). Typical sources are the Italian IdroLAB and Angaisa exports and the flat ELDAS profile.
 *
 * `mapping.columns` maps a target field to a header title or to a 0-based column index; fields it does not name are found through the
 * built-in header aliases (Italian, German, English), so a standard export needs no mapping at all. Besides the catalogue columns the
 * mapping accepts discount_1, discount_2, discount_3 and net_price (a net price per unit), which feed the price engine as inline terms.
 */
final class CsvExcelParser implements CatalogParser
{
    /**
     * @var array<string, list<string>>
     */
    public const array ALIASES = [
        'supplier_sku' => ['codicearticolo', 'codart', 'codice', 'articolo', 'artikelnummer', 'artikelnr', 'artnr', 'lieferantenartikelnummer', 'supplierpid', 'supplieraid', 'sku', 'articlecode', 'codicefornitore', 'codicearticolofornitore', 'itemnumber'],
        'manufacturer_code' => ['codiceproduttore', 'codicecostruttore', 'codiceprodotto', 'codprod', 'mpn', 'herstellerartikelnummer', 'herstellerartnr', 'herstellernr', 'manufacturercode', 'partnumber', 'manufacturerpartnumber'],
        'manufacturer_name' => ['marca', 'produttore', 'costruttore', 'brand', 'hersteller', 'herstellername', 'manufacturer', 'manufacturername'],
        'ean_gtin' => ['ean', 'ean13', 'gtin', 'codiceean', 'barcode', 'eancode', 'gtinean', 'codicebarre'],
        'short_description' => ['descrizione', 'descrizionebreve', 'descrizionearticolo', 'bezeichnung', 'kurztext', 'description', 'shortdescription', 'denominazione'],
        'long_description' => ['descrizionelunga', 'descrizioneestesa', 'langtext', 'longdescription', 'beschreibung'],
        'unit_of_measure' => ['um', 'unitadimisura', 'unita', 'einheit', 'mengeneinheit', 'unit', 'uom'],
        'list_price' => ['prezzolistino', 'listino', 'prezzo', 'prezzopubblico', 'prezzolistinounitario', 'preis', 'listenpreis', 'bruttopreis', 'price', 'listprice', 'preisbrutto'],
        'price_unit_multiplier' => ['moltiplicatore', 'moltiplicatoreprezzo', 'preiseinheit', 'preisbasis', 'priceunit', 'perunit', 'per', 'unitaprezzo'],
        'discount_family_code' => ['famigliasconto', 'famigliadisconto', 'codicefamigliasconto', 'codicesconto', 'rabattgruppe', 'discountgroup', 'famiglia', 'gruppoSconto'],
        'discount_1' => ['sconto1', 'sconto', 'rabatt1', 'rabatt', 'discount1', 'discount'],
        'discount_2' => ['sconto2', 'rabatt2', 'discount2'],
        'discount_3' => ['sconto3', 'rabatt3', 'discount3'],
        'net_price' => ['prezzonetto', 'nettopreis', 'netprice', 'prezzonettocliente', 'nettoprezzo'],
        'moq' => ['qtaminima', 'quantitaminima', 'quantitaminimaordinabile', 'qtaminimaordine', 'minimumorderquantity', 'moq', 'mindestbestellmenge'],
        'order_multiple' => ['multiplo', 'multiploordine', 'ordermultiple', 'verpackungseinheit', 'confezione', 'qtaconfezione'],
        'lead_time_days' => ['leadtime', 'giorniconsegna', 'tempodiconsegna', 'lieferfrist', 'lieferzeit', 'giorni'],
        'currency' => ['valuta', 'divisa', 'waehrung', 'wahrung', 'currency'],
        'vat_rate' => ['iva', 'aliquotaiva', 'mwst', 'mwstsatz', 'vat', 'vatrate'],
        'merchandise_group_code' => ['gruppomerceologico', 'famigliamerceologica', 'categoria', 'warengruppe', 'hauptwarengruppe', 'merchandisegroup', 'gruppo'],
        'etim_class_code' => ['classeetim', 'etimclass', 'etimklasse', 'etim'],
        'availability_status' => ['disponibilita', 'stato', 'status', 'verfugbarkeit', 'verfuegbarkeit'],
        'stock_quantity_supplier' => ['giacenza', 'stock', 'lagerbestand', 'disponibile', 'qtadisponibile'],
        'image_url' => ['immagine', 'urlimmagine', 'image', 'imageurl', 'bild', 'bildurl'],
        'datasheet_url' => ['schedatecnica', 'urlschedatecnica', 'datasheet', 'datenblatt', 'urlscheda'],
        'valid_from' => ['validodal', 'decorrenza', 'gueltigab', 'gultigab', 'validfrom'],
        'valid_until' => ['validoal', 'scadenza', 'gueltigbis', 'gultigbis', 'validuntil'],
    ];

    public function parse(string $path, ParseContext $context): Generator
    {
        $columns = [];
        $hasHeader = (bool) $context->option('has_header', true);
        $first = true;

        foreach ($this->rows($path, $context) as $number => $cells) {
            if ($first) {
                $first = false;
                $columns = $this->columns($hasHeader ? $cells : array_keys($cells), $context);

                if ($hasHeader) {
                    continue;
                }
            }

            if ($this->isEmpty($cells)) {
                continue;
            }

            $record = $this->record($cells, $columns, $context, $number);

            if ($record !== null) {
                yield $record;
            }
        }
    }

    /**
     * @param  list<string>  $header
     * @return array<string, int> target field => column index
     */
    private function columns(array $header, ParseContext $context): array
    {
        $normalized = [];

        foreach ($header as $index => $title) {
            $normalized[$index] = $this->key((string) $title);
        }

        $columns = [];
        $explicit = $context->mapping['columns'] ?? [];

        foreach (is_array($explicit) ? $explicit : [] as $target => $source) {
            if (! isset(self::ALIASES[$target])) {
                continue;
            }

            if (is_int($source) || (is_string($source) && ctype_digit($source))) {
                $columns[$target] = (int) $source;
            } else {
                $found = array_search($this->key((string) $source), $normalized, true);

                if ($found !== false) {
                    $columns[$target] = (int) $found;
                }
            }
        }

        foreach (self::ALIASES as $target => $aliases) {
            if (isset($columns[$target])) {
                continue;
            }

            foreach ($aliases as $alias) {
                $found = array_search($this->key($alias), $normalized, true);

                if ($found !== false) {
                    $columns[$target] = (int) $found;

                    break;
                }
            }
        }

        if (! isset($columns['supplier_sku']) && ! isset($columns['manufacturer_code'])) {
            throw SupplierCatalogException::because('missing_sku_column');
        }

        if (! isset($columns['list_price']) && ! isset($columns['net_price'])) {
            throw SupplierCatalogException::because('missing_price_column');
        }

        return $columns;
    }

    /**
     * @param  list<string>  $cells
     * @param  array<string, int>  $columns
     */
    private function record(array $cells, array $columns, ParseContext $context, int $line): ?CatalogRecord
    {
        $get = static fn (string $field): ?string => isset($columns[$field]) ? TextNormalizer::text($cells[$columns[$field]] ?? null) : null;

        $mpn = TextNormalizer::text($get('manufacturer_code'), 80);
        $sku = TextNormalizer::text($get('supplier_sku') ?? $mpn, 80);

        if ($sku === null) {
            $context->error($line, 'missing_supplier_sku');

            return null;
        }

        $net = TextNormalizer::decimal($get('net_price'));
        $list = TextNormalizer::decimal($get('list_price'));

        if ($list === null && $net === null) {
            $context->error($line, 'invalid_price');

            return null;
        }

        $currency = strtoupper((string) $get('currency'));
        $leadTime = TextNormalizer::decimal($get('lead_time_days'));

        $fields = array_filter([
            'manufacturer_code' => $mpn,
            'manufacturer_name' => TextNormalizer::text($get('manufacturer_name'), 120),
            'ean_gtin' => $get('ean_gtin'),
            'short_description' => TextNormalizer::text($get('short_description'), 500),
            'long_description' => $get('long_description'),
            'unit_of_measure' => TextNormalizer::unit($get('unit_of_measure')),
            'list_price' => $list ?? $net,
            'is_net_price' => $list === null ? true : null,
            'price_unit_multiplier' => isset($columns['price_unit_multiplier']) ? TextNormalizer::priceUnit(TextNormalizer::decimal($get('price_unit_multiplier'))) : null,
            'discount_family_code' => TextNormalizer::text($get('discount_family_code'), 40),
            'discount_1' => TextNormalizer::decimal($get('discount_1')),
            'discount_2' => TextNormalizer::decimal($get('discount_2')),
            'discount_3' => TextNormalizer::decimal($get('discount_3')),
            'net_price' => $list !== null ? $net : null,
            'moq' => TextNormalizer::decimal($get('moq')),
            'order_multiple' => TextNormalizer::decimal($get('order_multiple')),
            'lead_time_days' => $leadTime === null || $leadTime < 0 ? null : (int) min(65535, ceil($leadTime)),
            'currency' => strlen($currency) === 3 ? $currency : $context->currency,
            'vat_rate' => TextNormalizer::decimal($get('vat_rate')),
            'merchandise_group_code' => TextNormalizer::text($get('merchandise_group_code'), 40),
            'etim_class_code' => TextNormalizer::text($get('etim_class_code'), 16),
            'availability_status' => $this->availability($get('availability_status')),
            'stock_quantity_supplier' => TextNormalizer::decimal($get('stock_quantity_supplier')),
            'image_urls' => $get('image_url') === null ? null : [$get('image_url')],
            'datasheet_urls' => $get('datasheet_url') === null ? null : [$get('datasheet_url')],
            'valid_from' => TextNormalizer::date($get('valid_from')),
            'valid_until' => TextNormalizer::date($get('valid_until')),
        ], static fn (mixed $value): bool => $value !== null);

        return new CatalogRecord($sku, $fields, false, $line);
    }

    private function availability(?string $value): ?string
    {
        if ($value === null) {
            return null;
        }

        return match (true) {
            preg_match('/^(f|fuori|ausl|discont|eol|esaur)/i', $value) === 1 => 'discontinued',
            preg_match('/^(s|sosp|susp|gesp)/i', $value) === 1 => 'suspended',
            preg_match('/^(n|nuov|new|neu)/i', $value) === 1 => 'new',
            default => 'available',
        };
    }

    /**
     * @return Generator<int, list<string>>
     */
    private function rows(string $path, ParseContext $context): Generator
    {
        if ($this->isXlsx($path)) {
            yield from $this->xlsxRows($path, $context);

            return;
        }

        $delimiter = null;
        $buffer = '';
        $start = 0;

        foreach (LineReader::lines($path, $context->charset) as $number => $line) {
            if ($buffer === '') {
                $start = $number;
            }

            $buffer = $buffer === '' ? $line : $buffer."\n".$line;

            if (substr_count($buffer, '"') % 2 === 1) {
                continue;
            }

            $delimiter ??= (string) $context->option('delimiter', $this->delimiter($buffer));
            $cells = array_map(static fn (?string $cell): string => (string) $cell, str_getcsv($buffer, $delimiter, '"', ''));
            $buffer = '';

            yield $start => $cells;
        }
    }

    /**
     * @return Generator<int, list<string>>
     */
    private function xlsxRows(string $path, ParseContext $context): Generator
    {
        $reader = new XlsxReader;
        $reader->open($path);
        $wanted = (int) $context->option('sheet', 1);
        $number = 0;

        try {
            foreach ($reader->getSheetIterator() as $sheet) {
                if ($sheet->getIndex() + 1 !== $wanted) {
                    continue;
                }

                foreach ($sheet->getRowIterator() as $row) {
                    $number++;

                    yield $number => array_map(static fn (mixed $cell): string => match (true) {
                        $cell instanceof DateTimeInterface => $cell->format('Y-m-d'),
                        is_bool($cell) => $cell ? '1' : '0',
                        is_scalar($cell) => (string) $cell,
                        default => '',
                    }, array_values($row->toArray()));
                }
            }
        } finally {
            $reader->close();
        }
    }

    private function isXlsx(string $path): bool
    {
        $handle = @fopen($path, 'rb');

        if ($handle === false) {
            return false;
        }

        $magic = (string) fread($handle, 4);
        fclose($handle);

        return $magic === "PK\x03\x04";
    }

    private function delimiter(string $headerLine): string
    {
        return TextRecord::delimiter($headerLine, 1) ?? ',';
    }

    /**
     * @param  list<string>  $cells
     */
    private function isEmpty(array $cells): bool
    {
        foreach ($cells as $cell) {
            if (trim($cell) !== '') {
                return false;
            }
        }

        return true;
    }

    private function key(string $title): string
    {
        return strtolower(preg_replace('/[^A-Za-z0-9]+/', '', Str::ascii($title)) ?? '');
    }
}
