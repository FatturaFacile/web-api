<?php

declare(strict_types=1);

namespace Modules\SupplierCatalog\Application\Parsing;

use Modules\SupplierCatalog\Domain\Enums\ImportFormat;

/**
 * Recognizes the format of a price list from its first bytes: XLSX (zip signature), BMEcat 1.2 / 2005 and ELDAS (XML), DATANORM 4 / 5 (V and
 * A records), the METEL discount family file and the METEL price list, ELDAS flat files (German headers) and everything else delimited
 * as a column mapped CSV. The result is a suggestion: an explicit format of the upload always wins.
 */
final class FormatDetector
{
    public function detect(string $path): ImportFormat
    {
        $handle = @fopen($path, 'rb');

        if ($handle === false) {
            return ImportFormat::CSV_CUSTOM;
        }

        $head = (string) fread($handle, 65536);
        fclose($handle);

        if (str_starts_with($head, "PK\x03\x04")) {
            return ImportFormat::CSV_CUSTOM;
        }

        $head = ltrim($head, "\xEF\xBB\xBF \t\r\n");

        if (str_starts_with($head, '<')) {
            return $this->xml($head);
        }

        $text = mb_check_encoding($head, 'UTF-8') ? $head : mb_convert_encoding($head, 'UTF-8', 'Windows-1252');
        $lines = preg_split('/\r\n|\r|\n/', $text) ?: [];
        $first = (string) ($lines[0] ?? '');
        $second = (string) ($lines[1] ?? '');

        if (preg_match('/^V[ ;]/', $first) === 1 && preg_match('/^[ABTPWGSZ];/', $second) === 1 || preg_match('/^[AB];[NAL];/', $first) === 1) {
            return preg_match('/datanorm\s*5|^V;5|^V\s*5/i', $first) === 1 ? ImportFormat::DATANORM_5 : ImportFormat::DATANORM_4;
        }

        $header = strtolower($first);

        if (str_contains($header, 'famiglia') && str_contains($header, 'sconto') && TextRecord::delimiter($first, 2) !== null) {
            return ImportFormat::METEL_DISCOUNT;
        }

        if (str_contains($header, 'rabattgruppe') || str_contains($header, 'preiseinheit')) {
            return ImportFormat::ELDAS;
        }

        if (TextRecord::delimiter($first, 1) !== null || str_contains($first, ',')) {
            return TextRecord::delimiter($first, 6) !== null && preg_match('/\d{6,}/', $first) === 1 && ! preg_match('/[a-z]{4,}/i', $first) ? ImportFormat::METEL : ImportFormat::CSV_CUSTOM;
        }

        return strlen($first) >= 60 && preg_match('/\d{3,}/', $first) === 1 ? ImportFormat::METEL : ImportFormat::CSV_CUSTOM;
    }

    private function xml(string $head): ImportFormat
    {
        if (preg_match('/ELDAS|UDX\.ELDAS|ETIM-CH|RABATTGRUPPE/i', $head) === 1) {
            return ImportFormat::ELDAS;
        }

        if (preg_match('/<BMECAT[^>]*version\s*=\s*"2005/i', $head) === 1 || stripos($head, 'bmecat.org/bmecat/2005') !== false) {
            return ImportFormat::BMECAT_2005;
        }

        return ImportFormat::BMECAT_12;
    }
}
