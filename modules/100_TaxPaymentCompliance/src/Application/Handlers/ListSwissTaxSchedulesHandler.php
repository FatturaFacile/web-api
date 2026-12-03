<?php

declare(strict_types=1);

namespace Modules\TaxPaymentCompliance\Application\Handlers;

use Illuminate\Contracts\Pagination\LengthAwarePaginator;
use Modules\TaxPaymentCompliance\Application\Queries\ListSwissTaxSchedulesQuery;
use Modules\TaxPaymentCompliance\Application\Services\SwissTaxScheduleService;

/** Handles ListSwissTaxSchedulesQuery. */
final readonly class ListSwissTaxSchedulesHandler
{
    public function __construct(
        private SwissTaxScheduleService $service,
    ) {}

    public function handle(ListSwissTaxSchedulesQuery $query): LengthAwarePaginator
    {
        return $this->service->paginate($query->filters, $query->perPage);
    }
}
