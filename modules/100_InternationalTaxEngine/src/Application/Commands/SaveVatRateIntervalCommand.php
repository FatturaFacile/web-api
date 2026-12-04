<?php

declare(strict_types=1);

namespace Modules\InternationalTaxEngine\Application\Commands;

/**
 * Add or change a validity interval of a VAT code. A global code is copied into the company first (the copy overrides the global one for the company).
 */
final readonly class SaveVatRateIntervalCommand
{
    public function __construct(
        public string $vatCodeId,
        public string $validFromDate,
        public ?string $validToDate,
        public string $percentageRate,
        public ?string $estvFormCodeCh = null,
        public ?string $sdiNaturaCodeIt = null,
        public ?string $intervalId = null,
        public bool $closePrevious = false,
        public ?string $actorUserId = null,
    ) {}
}
