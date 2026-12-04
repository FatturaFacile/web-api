<?php

declare(strict_types=1);

namespace Modules\Fleet\Services\Import;

use Carbon\CarbonImmutable;
use Illuminate\Support\Str;
use Modules\Fleet\Exceptions\FleetCsvException;

/**
 * Reads the CSV of a fuel card (Q8, Eni, IP, DKV, UTA) or of Telepass into canonical rows. The delimiter, the number format
 * (1.234,56 or 1,234.56) and the date format are detected; the columns are found by the names the providers use in Italian,
 * German and English, and a company can name any column itself (column mapping by header name or by position).
 */
final class FleetCsvParser
{
    public const array Providers = ['auto', 'q8', 'eni', 'ip', 'dkv', 'uta', 'telepass', 'generic'];

    /** Providers whose rows are tolls instead of fuel. */
    public const array TollProviders = ['telepass'];

    /**
     * The canonical fields with the header names (normalized: lowercase letters and digits only) they are found by.
     *
     * @var array<string, list<string>>
     */
    public const array Aliases = [
        'date' => ['data', 'date', 'datum', 'datarifornimento', 'datatransazione', 'transactiondate', 'datadocumento', 'dataoperazione', 'datauscita', 'belegdatum', 'buchungsdatum', 'datetime', 'dataora', 'datumzeit', 'transaktionsdatum'],
        'plate' => ['targa', 'plate', 'licenseplate', 'platenumber', 'kennzeichen', 'numerotarga', 'targaveicolo', 'fahrzeugkennzeichen', 'immatriculation', 'registrationnumber'],
        'product' => ['prodotto', 'product', 'carburante', 'fueltype', 'produkt', 'descrizioneprodotto', 'articolo', 'tipoprodotto', 'kraftstoff', 'productdescription', 'warenart', 'combustible'],
        'quantity' => ['quantita', 'quantity', 'litri', 'liters', 'litres', 'menge', 'volume', 'kwh', 'qta', 'liter'],
        'net' => ['imponibile', 'netto', 'importonetto', 'netamount', 'nettobetrag', 'importoimponibile', 'net', 'nettowert'],
        'vat' => ['iva', 'importoiva', 'vat', 'mwst', 'vatamount', 'mehrwertsteuer', 'mwstbetrag', 'ivaimporto'],
        'gross' => ['importo', 'totale', 'importototale', 'lordo', 'gross', 'bruttobetrag', 'totalamount', 'amount', 'betrag', 'importolordo', 'totaleimporto', 'brutto', 'total'],
        'odometer' => ['km', 'chilometri', 'chilometraggio', 'odometer', 'kilometerstand', 'contachilometri', 'kmveicolo', 'kmstand', 'mileage'],
        'reference' => ['numerotransazione', 'transactionid', 'idtransazione', 'riferimento', 'reference', 'belegnummer', 'numerodocumento', 'scontrino', 'codicetransazione', 'numerooperazione', 'transaktionsnummer', 'receipt', 'ricevuta'],
        'station' => ['localita', 'stazione', 'station', 'impianto', 'puntovendita', 'tankstelle', 'ort', 'casello', 'tratta', 'caselloentrata', 'caselloUscita', 'location', 'luogo', 'merchant', 'esercente'],
        'currency' => ['valuta', 'currency', 'waehrung', 'wahrung', 'devise'],
    ];

    /** Fields every row needs: the date and the plate. The amount is checked with the row. */
    public const array Required = ['date', 'plate'];

    /**
     * @param  array<string, string|int>  $mapping  Canonical field => header name or 0-based column position, overriding the detection.
     */
    public function parse(string $content, string $provider = 'auto', array $mapping = []): ParsedCsv
    {
        $content = ltrim($content, "\xEF\xBB\xBF");
        $content = $this->toUtf8($content);

        if (trim($content) === '') {
            throw FleetCsvException::because('empty');
        }

        $delimiter = $this->delimiter($content);
        $records = $this->records($content, $delimiter);

        if (count($records) < 2) {
            throw FleetCsvException::because('no_rows');
        }

        $headers = array_map(static fn (string $header): string => trim($header), array_shift($records)['values']);
        $columns = $this->columns($headers, $mapping);

        foreach (self::Required as $field) {
            if (! array_key_exists($field, $columns)) {
                throw FleetCsvException::because('missing_column', ['column' => $field]);
            }
        }

        if (! array_key_exists('gross', $columns) && ! array_key_exists('net', $columns)) {
            throw FleetCsvException::because('missing_column', ['column' => 'gross']);
        }

        $provider = $this->detectProvider($provider, $headers);
        $rows = [];

        foreach ($records as $record) {
            $values = [];

            foreach ($columns as $field => $index) {
                $values[$field] = trim($record['values'][$index] ?? '');
            }

            $rows[] = ['line' => $record['line'], 'values' => $values];
        }

        return new ParsedCsv($provider, $delimiter, $headers, array_map(static fn (int $index): string => $headers[$index] ?? (string) $index, $columns), $rows);
    }

    /**
     * Decimal of a number written in the Italian, Swiss, German or English style; null when it is not a number.
     */
    public static function decimal(string $value): ?string
    {
        $text = trim(str_ireplace(['€', 'eur', 'chf', 'fr.', "\u{00A0}", ' ', "'", '’'], '', $value));

        if ($text === '' || preg_match('/^[-+]?[0-9.,]+$/', $text) !== 1) {
            return null;
        }

        $negative = str_starts_with($text, '-');
        $text = ltrim($text, '+-');
        $lastComma = strrpos($text, ',');
        $lastDot = strrpos($text, '.');

        if ($lastComma !== false && $lastDot !== false) {
            $decimalSeparator = $lastComma > $lastDot ? ',' : '.';
        } elseif ($lastComma !== false) {
            $decimalSeparator = substr_count($text, ',') === 1 ? ',' : null;
        } elseif ($lastDot !== false) {
            $decimalSeparator = substr_count($text, '.') === 1 ? '.' : null;
        } else {
            $decimalSeparator = null;
        }

        if ($decimalSeparator === null) {
            $text = str_replace([',', '.'], '', $text);
        } else {
            $thousands = $decimalSeparator === ',' ? '.' : ',';
            $text = str_replace($decimalSeparator, '.', str_replace($thousands, '', $text));
        }

        if ($text === '' || ! is_numeric($text)) {
            return null;
        }

        return ($negative ? '-' : '').$text;
    }

    public static function date(string $value): ?CarbonImmutable
    {
        $text = trim($value);

        foreach (['d/m/Y H:i:s', 'd/m/Y H:i', 'd/m/Y', 'd.m.Y H:i:s', 'd.m.Y H:i', 'd.m.Y', 'd-m-Y H:i:s', 'd-m-Y', 'Y-m-d H:i:s', 'Y-m-d\TH:i:s', 'Y-m-d', 'd/m/y', 'd.m.y', 'Ymd'] as $format) {
            $date = CarbonImmutable::createFromFormat('!'.$format, $text);
            $errors = CarbonImmutable::getLastErrors();

            if ($date !== null && ($errors === false || ($errors['warning_count'] === 0 && $errors['error_count'] === 0))) {
                return $date;
            }
        }

        return null;
    }

    /**
     * Fuel type of the product text of a card row (null when it is not a fuel or a charge).
     */
    public static function fuelType(string $product): ?string
    {
        $text = Str::of($product)->ascii()->lower()->value();

        foreach ([
            'electricity_kwh' => ['elettr', 'electric', 'ricaric', 'kwh', 'strom', 'charging', 'ladung'],
            'lpg' => ['gpl', 'lpg', 'autogas'],
            'cng' => ['metano', 'cng', 'erdgas', 'methane'],
            'diesel' => ['gasolio', 'diesel', 'hvo', 'gazole'],
            'petrol' => ['benzina', 'petrol', 'unleaded', 'super', 'gasoline', 'bleifrei', 'e10', 'e5', 'essence', 'eurosuper', 'verde'],
        ] as $fuel => $needles) {
            foreach ($needles as $needle) {
                if (str_contains($text, $needle)) {
                    return $fuel;
                }
            }
        }

        return null;
    }

    public static function normalize(string $header): string
    {
        return preg_replace('/[^a-z0-9]/', '', Str::of($header)->ascii()->lower()->value()) ?? '';
    }

    /**
     * @param  list<string>  $headers
     * @param  array<string, string|int>  $mapping
     * @return array<string, int> canonical field => column index
     */
    private function columns(array $headers, array $mapping): array
    {
        $normalized = array_map(static fn (string $header): string => self::normalize($header), $headers);
        $columns = [];

        foreach (self::Aliases as $field => $aliases) {
            if (isset($mapping[$field]) && $mapping[$field] !== '') {
                $index = $this->mappedIndex($mapping[$field], $headers, $normalized);

                if ($index === null) {
                    throw FleetCsvException::because('unknown_column', ['column' => (string) $mapping[$field]]);
                }

                $columns[$field] = $index;

                continue;
            }

            foreach (array_map('strtolower', $aliases) as $alias) {
                $found = array_search($alias, $normalized, true);

                if ($found !== false && ! in_array($found, $columns, true)) {
                    $columns[$field] = (int) $found;

                    break;
                }
            }
        }

        return $columns;
    }

    /**
     * @param  list<string>  $headers
     * @param  list<string>  $normalized
     */
    private function mappedIndex(string|int $target, array $headers, array $normalized): ?int
    {
        if (is_int($target) || ctype_digit((string) $target)) {
            $index = (int) $target;

            return $index >= 0 && $index < count($headers) ? $index : null;
        }

        $found = array_search(self::normalize((string) $target), $normalized, true);

        return $found === false ? null : (int) $found;
    }

    /**
     * @param  list<string>  $headers
     */
    private function detectProvider(string $provider, array $headers): string
    {
        $provider = strtolower($provider);

        if (! in_array($provider, self::Providers, true)) {
            throw FleetCsvException::because('unknown_provider', ['provider' => $provider]);
        }

        if ($provider !== 'auto') {
            return $provider;
        }

        $joined = implode(' ', array_map(static fn (string $header): string => self::normalize($header), $headers));

        foreach (['telepass' => ['casello', 'tratta', 'telepass', 'viacard'], 'dkv' => ['dkv'], 'uta' => ['uta'], 'q8' => ['q8', 'kuwait'], 'eni' => ['enistation', 'eniplenitude', 'agip'], 'ip' => ['italiana petroli', 'ipcard']] as $name => $needles) {
            foreach ($needles as $needle) {
                if (str_contains($joined, str_replace(' ', '', $needle))) {
                    return $name;
                }
            }
        }

        return 'generic';
    }

    private function delimiter(string $content): string
    {
        $firstLine = strtok($content, "\r\n") ?: '';
        $best = ';';
        $bestCount = -1;

        foreach ([';', ',', "\t", '|'] as $candidate) {
            $count = substr_count($firstLine, $candidate);

            if ($count > $bestCount) {
                $best = $candidate;
                $bestCount = $count;
            }
        }

        return $best;
    }

    /**
     * @return list<array{line: int, values: list<string>}>
     */
    private function records(string $content, string $delimiter): array
    {
        $stream = fopen('php://temp', 'r+');

        if ($stream === false) {
            throw FleetCsvException::because('unreadable');
        }

        fwrite($stream, $content);
        rewind($stream);
        $records = [];
        $line = 0;

        while (($row = fgetcsv($stream, 0, $delimiter, '"', '')) !== false) {
            $line++;

            if ($row === [null] || count(array_filter($row, static fn (?string $cell): bool => $cell !== null && trim($cell) !== '')) === 0) {
                continue;
            }

            $records[] = ['line' => $line, 'values' => array_map(static fn (?string $cell): string => (string) $cell, $row)];
        }

        fclose($stream);

        return $records;
    }

    private function toUtf8(string $content): string
    {
        if (mb_check_encoding($content, 'UTF-8')) {
            return $content;
        }

        return mb_convert_encoding($content, 'UTF-8', 'ISO-8859-1');
    }
}
