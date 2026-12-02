<?php

declare(strict_types=1);

namespace Modules\TaxPaymentCompliance\Application\Queries;

/** The drawer of the tax credits available for offset. */
final readonly class GetAvailableTaxCreditsDrawerQuery
{
    public function __construct(
        public ?string $on = null,
    ) {}
}
