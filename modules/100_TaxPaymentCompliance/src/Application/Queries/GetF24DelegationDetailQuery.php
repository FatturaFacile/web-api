<?php

declare(strict_types=1);

namespace Modules\TaxPaymentCompliance\Application\Queries;

/** One F24 delegation with its lines, validation issues and totals. */
final readonly class GetF24DelegationDetailQuery
{
    public function __construct(
        public string $id,
    ) {}
}
