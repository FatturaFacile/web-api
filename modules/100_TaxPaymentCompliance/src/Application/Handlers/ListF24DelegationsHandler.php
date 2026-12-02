<?php

declare(strict_types=1);

namespace Modules\TaxPaymentCompliance\Application\Handlers;

use Illuminate\Contracts\Pagination\LengthAwarePaginator;
use Modules\TaxPaymentCompliance\Application\Queries\ListF24DelegationsQuery;
use Modules\TaxPaymentCompliance\Application\Services\F24DelegationService;

/** Handles ListF24DelegationsQuery. */
final readonly class ListF24DelegationsHandler
{
    public function __construct(
        private F24DelegationService $service,
    ) {}

    public function handle(ListF24DelegationsQuery $query): LengthAwarePaginator
    {
        return $this->service->paginate($query->filters, $query->perPage);
    }
}
