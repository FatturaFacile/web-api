<?php

declare(strict_types=1);

namespace Modules\TaxPaymentCompliance\Application\Queries;

/** Paginated list of the Swiss installment schedules. */
final readonly class ListSwissTaxSchedulesQuery
{
    public function __construct(
        public array $filters,
        public int $perPage,
    ) {}
}
