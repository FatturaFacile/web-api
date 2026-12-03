<?php

declare(strict_types=1);

namespace Modules\PlatformScalability\Support\Export;

/**
 * Writes rows one at a time to a stream, so the memory used does not depend on the number of rows.
 */
interface RowWriter
{
    public function mime(): string;

    public function extension(): string;

    /**
     * @param  resource  $stream
     * @param  list<string>  $columns
     */
    public function begin($stream, array $columns): void;

    /**
     * @param  resource  $stream
     * @param  array<string, scalar|null>  $row
     */
    public function row($stream, array $row): void;

    /**
     * @param  resource  $stream
     */
    public function end($stream): void;
}
