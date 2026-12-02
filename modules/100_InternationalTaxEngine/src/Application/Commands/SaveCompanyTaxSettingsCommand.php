<?php

declare(strict_types=1);

namespace Modules\InternationalTaxEngine\Application\Commands;

/**
 * Change the cross-border settings of the company (fiscal country, VIES / UID status, voluntary OSS and Swiss mail-order elections). Only the keys that
 * are present change.
 */
final readonly class SaveCompanyTaxSettingsCommand
{
    /**
     * @param  array<string, mixed>  $values
     */
    public function __construct(public array $values) {}
}
