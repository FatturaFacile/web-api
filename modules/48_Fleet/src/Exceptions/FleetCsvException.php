<?php

declare(strict_types=1);

namespace Modules\Fleet\Exceptions;

use RuntimeException;

/**
 * A fuel card or toll file that cannot be read as a whole (empty, no rows, a required column that cannot be found).
 */
final class FleetCsvException extends RuntimeException
{
    private function __construct(public readonly string $reason, string $message)
    {
        parent::__construct($message);
    }

    /**
     * @param  array<string, string|int>  $replace
     */
    public static function because(string $reason, array $replace = []): self
    {
        return new self($reason, (string) __('fleet_fiscal_errors.csv.'.$reason, $replace));
    }
}
