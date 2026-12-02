<?php

declare(strict_types=1);

namespace Modules\SupplierCatalog\Application\Parsing;

use Modules\SupplierCatalog\Domain\Enums\ImportFormat;

/**
 * What a parser needs besides the file: the resolved format, the charset of text formats, the default currency of the price list, the
 * column mapping and the options of the upload, and the sink of the row errors (capped: a broken 5M row file must not fill the memory).
 */
final class ParseContext
{
    public const int MAX_LOGGED_ERRORS = 200;

    public int $errorCount = 0;

    /**
     * @var list<array{line: int, message: string}>
     */
    public array $errors = [];

    /**
     * Facts a parser learns while reading (header currency, merchandise groups) for the import summary.
     *
     * @var array<string, mixed>
     */
    public array $learned = [];

    /**
     * @param  array<string, mixed>  $mapping
     * @param  array<string, mixed>  $options
     */
    public function __construct(
        public readonly ImportFormat $format,
        public readonly string $charset = 'UTF-8',
        public string $currency = 'EUR',
        public readonly array $mapping = [],
        public readonly array $options = [],
    ) {}

    public function error(int $line, string $message): void
    {
        $this->errorCount++;

        if (count($this->errors) < self::MAX_LOGGED_ERRORS) {
            $this->errors[] = ['line' => $line, 'message' => $message];
        }
    }

    public function option(string $key, mixed $default = null): mixed
    {
        return $this->options[$key] ?? $default;
    }
}
