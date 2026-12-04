<?php

declare(strict_types=1);

namespace Modules\Fleet\Services\Import;

/**
 * A fuel card or toll file read into canonical rows.
 */
final readonly class ParsedCsv
{
    /**
     * @param  list<string>  $headers
     * @param  array<string, string>  $columns  Canonical field => the header it was read from.
     * @param  list<array{line: int, values: array<string, string>}>  $rows
     */
    public function __construct(
        public string $provider,
        public string $delimiter,
        public array $headers,
        public array $columns,
        public array $rows,
    ) {}
}
