<?php

declare(strict_types=1);

namespace Modules\TaxPaymentCompliance\Application\Queries;

/** Paginated list of the F24 delegations. */
final readonly class ListF24DelegationsQuery
{
    public function __construct(
        public array $filters,
        public int $perPage,
    ) {}
}
