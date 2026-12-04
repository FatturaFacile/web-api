<?php

declare(strict_types=1);

namespace Modules\Wms\Scanning\Services;

use Modules\Wms\Picking\Support\Gs1;
use Modules\Wms\Scanning\Gs1\AicCode;
use Modules\Wms\Scanning\Gs1\DecodedScan;
use Modules\Wms\Scanning\Gs1\EpcDecoder;
use Modules\Wms\Scanning\Gs1\Gs1Catalog;
use Modules\Wms\Scanning\Gs1\Gs1Parser;

/**
 * Turns the raw string a scanner delivered into a {@see DecodedScan}, without touching the database: the symbology
 * identifier (]C1, ]d2, ]Q3, ]e0...) and keyboard suffixes are stripped, then the code is read as an RFID EPC, a GS1 element
 * string, an EAN/UPC/GTIN-14, an SSCC, a GS1 Digital Link URL, a QR JSON payload or a plain internal code (SKU, bin, LPN).
 * The Italian pharmaceutical code (AIC) is recognised in its three forms: Code 39 "A" + 9 digits (kind `aic`), and the GTIN
 * "380..." / "0380..." of an EAN-13 or of a GS1 DataMatrix, which gains the `aic` attribute.
 */
final class ScanDecoder
{
    /** Names of the symbology identifiers: first letter after "]" with its modifier. */
    private const array SYMBOLOGIES = [
        'C1' => 'gs1_128', 'C0' => 'code128', 'C2' => 'code128', 'd2' => 'gs1_datamatrix', 'd1' => 'datamatrix', 'Q3' => 'gs1_qr',
        'Q1' => 'qr', 'Q2' => 'qr', 'e0' => 'gs1_databar', 'E0' => 'ean13', 'E4' => 'ean8', 'A0' => 'code39', 'I1' => 'itf14', 'I0' => 'itf',
    ];

    private const array GS1_SYMBOLOGIES = ['gs1_128', 'gs1_datamatrix', 'gs1_qr', 'gs1_databar'];

    public function __construct(
        private readonly Gs1Parser $parser,
        private readonly EpcDecoder $epc,
    ) {}

    public function decode(string $raw): DecodedScan
    {
        [$identifier, $symbology, $text] = $this->split($raw);

        if ($text === '') {
            return $this->result($raw, '', $identifier, $symbology, 'code', false, [], [], null, ['empty'], []);
        }

        if ($this->epc->looksLikeEpc($text)) {
            $epc = $this->epc->decode($text);

            if ($epc !== null) {
                $attributes = array_filter(['gtin' => $epc['gtin'] ?? null, 'serial' => $epc['serial'] ?? null, 'sscc' => $epc['sscc'] ?? null]);

                return $this->result($raw, $text, $identifier, 'epc_rfid', 'epc', false, [], $attributes, $epc, [], []);
            }
        }

        $pharma = $this->pharmaCode($raw, $text, $identifier, $symbology);

        if ($pharma !== null) {
            return $pharma;
        }

        $gs1Carrier = in_array($symbology, self::GS1_SYMBOLOGIES, true);

        if ($gs1Carrier || $this->looksLikeGs1($text)) {
            $parsed = $this->parser->parse($text);

            if ($parsed['elements'] !== []) {
                return $this->result($raw, $text, $identifier, $symbology, 'gs1', true, $parsed['elements'], $this->attributes($parsed['elements']), null, $parsed['errors'], []);
            }
        }

        if (preg_match('#^https?://#i', $text) === 1) {
            return $this->url($raw, $text, $identifier, $symbology);
        }

        if (str_starts_with($text, '{')) {
            return $this->json($raw, $text, $identifier, $symbology);
        }

        if (ctype_digit($text)) {
            $kind = match (strlen($text)) {
                8 => 'ean8',
                12 => 'upca',
                13 => 'ean13',
                14 => 'gtin14',
                18 => 'sscc',
                default => null,
            };

            if ($kind !== null) {
                $valid = Gs1::checkDigit(substr($text, 0, -1)) === (int) substr($text, -1);
                $key = $kind === 'sscc' ? 'sscc' : 'gtin';
                $attributes = [$key => $text];
                $aic = $valid && $key === 'gtin' ? AicCode::fromGtin($text) : null;

                if ($aic !== null) {
                    $attributes['aic'] = $aic;
                }

                return $this->result($raw, $text, $identifier, $symbology === 'unknown' ? $kind : $symbology, $kind, false, [], $attributes, null, [], $valid ? [] : ['check_digit']);
            }
        }

        return $this->result($raw, $text, $identifier, $symbology, 'code', false, [], [], null, [], []);
    }

    /**
     * @return array{0: ?string, 1: string, 2: string}
     */
    private function split(string $raw): array
    {
        $text = trim(str_replace(['<GS>', '{GS}', '^]'], Gs1Catalog::GROUP_SEPARATOR, $raw));
        $identifier = null;
        $symbology = 'unknown';

        if (preg_match('/^\](\w)(\w)/', $text, $match) === 1) {
            $identifier = $match[0];
            $symbology = self::SYMBOLOGIES[$match[1].$match[2]] ?? 'unknown';
            $text = substr($text, 3);
        }

        return [$identifier, $symbology, trim($text, " \t\r\n")];
    }

    /**
     * An element string without a GS1 symbology identifier: bracketed AIs, a group separator, or a long digit string that
     * parses cleanly (an SSCC or GTIN is always among its AIs).
     */
    private function looksLikeGs1(string $text): bool
    {
        if (preg_match('/^\(\d{2,4}\)/', $text) === 1 || str_contains($text, Gs1Catalog::GROUP_SEPARATOR)) {
            return true;
        }

        if (strlen($text) < 16 || preg_match('/^\d{2}/', $text) !== 1 || Gs1Catalog::matchPrefix($text) === null) {
            return false;
        }

        $parsed = $this->parser->parse($text);
        $keys = array_column($parsed['elements'], 'key');

        return $parsed['errors'] === [] && (in_array('gtin', $keys, true) || in_array('sscc', $keys, true));
    }

    /**
     * @param  list<array{ai: string, key: string, kind: string, raw: string, value: string, unit: ?string, valid: bool, error: ?string}>  $elements
     * @return array<string, string>
     */
    private function attributes(array $elements): array
    {
        $attributes = [];

        foreach ($elements as $element) {
            if (! $element['valid']) {
                continue;
            }

            $role = Gs1Catalog::INTERNAL_ROLES[$element['ai']] ?? null;
            $attributes[$role ?? $element['key']] ??= $element['value'];
        }

        $aic = $this->parser->pharmaAic($elements);

        if ($aic !== null) {
            $attributes['aic'] = $aic;
        }

        return $attributes;
    }

    /**
     * The Code 39 form of the Italian pharmaceutical code, "A" + nine digits (the bollino). With a valid check character it is an
     * `aic` code carrying the AIC and its GTIN-14; with a wrong one it is refused when the scanner said Code 39 (a misread
     * bollino), and left to the plain code reading otherwise (an internal code that happens to start with "A").
     */
    private function pharmaCode(string $raw, string $text, ?string $identifier, string $symbology): ?DecodedScan
    {
        $aic = AicCode::fromCode39($text);

        if ($aic === null) {
            return null;
        }

        $symbology = $symbology === 'unknown' ? 'code39' : $symbology;

        if (AicCode::isValid($aic)) {
            return $this->result($raw, $text, $identifier, $symbology, 'aic', false, [], ['aic' => $aic, 'gtin' => AicCode::toGtin14($aic)], null, [], []);
        }

        if ($symbology === 'code39' && $identifier !== null) {
            return $this->result($raw, $text, $identifier, $symbology, 'aic', false, [], [], null, ['check_digit:aic'], []);
        }

        return null;
    }

    private function url(string $raw, string $text, ?string $identifier, string $symbology): DecodedScan
    {
        $path = (string) parse_url($text, PHP_URL_PATH);
        parse_str((string) parse_url($text, PHP_URL_QUERY), $query);
        $segments = array_values(array_filter(explode('/', $path), static fn (string $part): bool => $part !== ''));
        $pairs = [];

        // GS1 Digital Link: /01/{gtin}/10/{lot}/21/{serial}?17=270630
        foreach ($segments as $index => $segment) {
            if (ctype_digit($segment) && Gs1Catalog::find($segment) !== null && isset($segments[$index + 1])) {
                $pairs[$segment] = rawurldecode($segments[$index + 1]);
            }
        }

        foreach ($query as $key => $value) {
            if (is_string($value) && ctype_digit((string) $key) && Gs1Catalog::find((string) $key) !== null) {
                $pairs[(string) $key] = $value;
            }
        }

        if (isset($pairs['01']) || isset($pairs['00'])) {
            $bracketed = implode('', array_map(static fn (string $ai, string $value): string => "({$ai}){$value}", array_keys($pairs), $pairs));
            $parsed = $this->parser->parse($bracketed);

            return $this->result($raw, $text, $identifier, 'gs1_digital_link', 'gs1', true, $parsed['elements'], $this->attributes($parsed['elements']), null, $parsed['errors'], []);
        }

        return $this->result($raw, $text, $identifier, $symbology, 'url', false, [], ['url' => $text], null, [], []);
    }

    private function json(string $raw, string $text, ?string $identifier, string $symbology): DecodedScan
    {
        $data = json_decode($text, true);

        if (! is_array($data)) {
            return $this->result($raw, $text, $identifier, $symbology, 'code', false, [], [], null, ['malformed_json'], []);
        }

        $aliases = [
            'gtin' => ['gtin', 'ean'], 'sku' => ['sku', 'item'], 'lot' => ['lot', 'batch'], 'serial' => ['serial', 'sn'],
            'location' => ['bin', 'location'], 'sscc' => ['sscc'], 'expiry_date' => ['expiry', 'expiry_date', 'expires'], 'count' => ['qty', 'quantity'],
        ];
        $attributes = [];

        foreach ($aliases as $key => $names) {
            foreach ($names as $name) {
                if (isset($data[$name]) && is_scalar($data[$name]) && (string) $data[$name] !== '') {
                    $attributes[$key] = (string) $data[$name];

                    break;
                }
            }
        }

        return $this->result($raw, $text, $identifier, $symbology === 'unknown' ? 'qr' : $symbology, 'json', false, [], $attributes, null, [], []);
    }

    /**
     * @param  list<array{ai: string, key: string, kind: string, raw: string, value: string, unit: ?string, valid: bool, error: ?string}>  $elements
     * @param  array<string, string>  $attributes
     * @param  array<string, mixed>|null  $epc
     * @param  list<string>  $errors
     * @param  list<string>  $warnings
     */
    private function result(string $raw, string $normalized, ?string $identifier, string $symbology, string $kind, bool $isGs1, array $elements, array $attributes, ?array $epc, array $errors, array $warnings): DecodedScan
    {
        return new DecodedScan($raw, $normalized, $identifier, $symbology, $kind, $isGs1, $elements, $attributes, $epc, $errors, $warnings);
    }
}
