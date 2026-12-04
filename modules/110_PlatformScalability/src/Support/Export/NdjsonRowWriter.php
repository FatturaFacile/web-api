<?php

declare(strict_types=1);

namespace Modules\PlatformScalability\Support\Export;

/**
 * Newline delimited JSON: one object per line, readable by a client while it is still downloading.
 */
final class NdjsonRowWriter implements RowWriter
{
    public function mime(): string
    {
        return 'application/x-ndjson';
    }

    public function extension(): string
    {
        return 'ndjson';
    }

    public function begin($stream, array $columns): void {}

    public function row($stream, array $row): void
    {
        fwrite($stream, json_encode($row, JSON_UNESCAPED_UNICODE | JSON_UNESCAPED_SLASHES | JSON_THROW_ON_ERROR)."\n");
    }

    public function end($stream): void {}
}
