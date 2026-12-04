<?php

declare(strict_types=1);

namespace Modules\InternationalTaxEngine\Application\Services;

/**
 * Year-to-date volumes of the threshold ledger in minor units.
 */
final readonly class CompanySettingsSnapshot
{
    public function __construct(public int $euVolumeEurMinor, public int $chVolumeChfMinor) {}
}
