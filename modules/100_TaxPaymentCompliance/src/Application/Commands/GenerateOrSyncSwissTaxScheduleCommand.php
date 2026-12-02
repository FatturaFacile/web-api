<?php

declare(strict_types=1);

namespace Modules\TaxPaymentCompliance\Application\Commands;

/** Builds or updates the installment plan of an IFD / cantonal / ESTV / Verrechnungssteuer authority for a tax year. */
final readonly class GenerateOrSyncSwissTaxScheduleCommand
{
    public function __construct(
        public array $input,
        public ?string $userId = null,
    ) {}
}
