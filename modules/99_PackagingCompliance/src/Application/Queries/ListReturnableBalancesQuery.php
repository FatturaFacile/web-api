<?php

declare(strict_types=1);

namespace Modules\PackagingCompliance\Application\Queries;

/**
 * Balances of the returnable containers by partner and container type (the dashboard).
 */
final readonly class ListReturnableBalancesQuery
{
    /**
     * @param  array<string, mixed>  $filters  partner_id, partner_role, container_type_id, container_kind, overdue
     */
    public function __construct(public array $filters = [], public ?string $referenceDate = null) {}
}
