<?php

declare(strict_types=1);

namespace Modules\Fleet\Exceptions;

use RuntimeException;

/**
 * A fiscal calculation that cannot be done with the data of the vehicle (missing ACI tariff, missing CO2 emissions or purchase
 * price). The code names the missing fact; callers report it per vehicle instead of stopping the whole run.
 */
final class FleetFiscalException extends RuntimeException
{
    /**
     * @param  array<string, string|int>  $replace
     */
    private function __construct(public readonly string $reason, string $message, public readonly array $replace = [])
    {
        parent::__construct($message);
    }

    /**
     * @param  array<string, string|int>  $replace
     */
    public static function because(string $reason, array $replace = []): self
    {
        return new self($reason, (string) __('fleet_fiscal_errors.fiscal.'.$reason, $replace), $replace);
    }
}
