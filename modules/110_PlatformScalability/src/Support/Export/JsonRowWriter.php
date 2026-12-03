<?php

declare(strict_types=1);

namespace Modules\PlatformScalability\Support\Export;

/**
 * A single JSON array written element by element (valid JSON, flat memory).
 */
final class JsonRowWriter implements RowWriter
{
    private bool $first = true;

    public function mime(): string
    {
        return 'application/json';
    }

    public function extension(): string
    {
        return 'json';
    }

    public function begin($stream, array $columns): void
    {
        $this->first = true;
        fwrite($stream, '[');
    }

    public function row($stream, array $row): void
    {
        fwrite($stream, ($this->first ? '' : ',')."\n".json_encode($row, JSON_UNESCAPED_UNICODE | JSON_UNESCAPED_SLASHES | JSON_THROW_ON_ERROR));
        $this->first = false;
    }

    public function end($stream): void
    {
        fwrite($stream, "\n]\n");
    }
}
