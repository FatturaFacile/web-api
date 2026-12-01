<?php

declare(strict_types=1);

namespace Modules\TaxPaymentCompliance\Application\Handlers;

use Carbon\CarbonImmutable;
use Illuminate\Support\Collection;
use Modules\TaxPaymentCompliance\Application\Queries\GetAvailableTaxCreditsDrawerQuery;
use Modules\TaxPaymentCompliance\Application\Services\TaxCreditService;
use Modules\TaxPaymentCompliance\Models\TaxCredit;

/** Handles GetAvailableTaxCreditsDrawerQuery. */
final readonly class GetAvailableTaxCreditsDrawerHandler
{
    public function __construct(
        private TaxCreditService $service,
    ) {}

    /** @return array{credits: Collection<int, TaxCredit>, totals: array{original: string, used: string, residual: string}} */
    public function handle(GetAvailableTaxCreditsDrawerQuery $query): array
    {
        return $this->service->drawer($query->on === null ? null : CarbonImmutable::parse($query->on));
    }
}
