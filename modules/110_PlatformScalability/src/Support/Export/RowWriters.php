<?php

declare(strict_types=1);

namespace Modules\PlatformScalability\Support\Export;

use Modules\PlatformScalability\Support\ScalabilityException;

/**
 * The export formats the platform streams.
 */
final class RowWriters
{
    public const FORMATS = ['csv', 'json', 'ndjson', 'xml'];

    public static function make(string $format): RowWriter
    {
        return match ($format) {
            'csv' => new CsvRowWriter,
            'json' => new JsonRowWriter,
            'ndjson' => new NdjsonRowWriter,
            'xml' => new XmlRowWriter,
            default => throw ScalabilityException::unknownFormat($format),
        };
    }
}
