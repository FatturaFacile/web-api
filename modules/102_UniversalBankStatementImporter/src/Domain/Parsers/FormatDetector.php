<?php

declare(strict_types=1);

namespace Modules\UniversalBankStatementImporter\Domain\Parsers;

use Modules\UniversalBankStatementImporter\Domain\Enums\FileFormat;
use Modules\UniversalBankStatementImporter\Domain\Exceptions\StatementParseException;

/**
 * Finds the format of an uploaded statement from its content (preferred: a `.txt` may be an MT940 or a CSV) and its extension.
 */
final class FormatDetector
{
    /** @var array<int|string, FileFormat> */
    private const array EXTENSIONS = [
        'mt940' => FileFormat::MT940, 'sta' => FileFormat::MT940, '940' => FileFormat::MT940, 'swi' => FileFormat::MT940, 'mt942' => FileFormat::MT942,
        'bai' => FileFormat::BAI2, 'bai2' => FileFormat::BAI2,
        'ofx' => FileFormat::OFX, 'qfx' => FileFormat::OFX,
        'qif' => FileFormat::QIF,
        'csv' => FileFormat::CSV, 'tsv' => FileFormat::CSV,
        'xlsx' => FileFormat::XLSX, 'xls' => FileFormat::XLSX, 'ods' => FileFormat::XLSX,
    ];

    /**
     * @throws StatementParseException when the content is empty
     */
    public function detect(string $content, string $fileName): FileFormat
    {
        if (trim($content) === '') {
            throw new StatementParseException('file_empty');
        }

        if (str_starts_with($content, "PK\x03\x04") || str_starts_with($content, "\xD0\xCF\x11\xE0")) {
            return FileFormat::XLSX;
        }

        $head = ltrim(substr($content, 0, 4096), "\xEF\xBB\xBF \t\r\n");

        if (preg_match('/^(?:\{1:|:20:)/', $head) === 1 || preg_match('/^:\d{2}[A-Z]?:/m', $head) === 1) {
            return preg_match('/^:(?:34F|13D|90[DC]):/m', $content) === 1 ? FileFormat::MT942 : FileFormat::MT940;
        }

        if (preg_match('/^01,/', $head) === 1) {
            return FileFormat::BAI2;
        }

        if (preg_match('/^OFXHEADER:|<OFX[ >]/i', $head) === 1 || stripos($content, '<STMTTRN>') !== false) {
            return FileFormat::OFX;
        }

        if (preg_match('/^!(?:Type|Account|Option)/i', $head) === 1) {
            return FileFormat::QIF;
        }

        return self::EXTENSIONS[strtolower(pathinfo($fileName, PATHINFO_EXTENSION))] ?? FileFormat::CSV;
    }
}
