<?php

declare(strict_types=1);

namespace Modules\CollectionRemittances\Application\Queries;

use Illuminate\Contracts\Pagination\LengthAwarePaginator;
use Modules\CollectionRemittances\Application\Services\MandateService;
use Modules\CollectionRemittances\Models\DirectDebitMandate;

/**
 * Searchable, filterable archive of the direct debit mandates (scheme, status, sequence type, customer, text on UMR, debtor name and IBAN).
 */
final readonly class GetDirectDebitMandatesQuery
{
    public function __construct(private MandateService $mandates) {}

    /**
     * @param  array<string, mixed>  $filters
     * @return LengthAwarePaginator<int, DirectDebitMandate>
     */
    public function __invoke(array $filters, int $perPage): LengthAwarePaginator
    {
        return $this->mandates->paginate($filters, $perPage);
    }
}
