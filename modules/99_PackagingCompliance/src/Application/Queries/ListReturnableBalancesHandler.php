<?php

declare(strict_types=1);

namespace Modules\PackagingCompliance\Application\Queries;

use Modules\PackagingCompliance\Application\Services\ReturnableLedgerService;
use Modules\PackagingCompliance\Domain\Support\Dec;

final class ListReturnableBalancesHandler
{
    public function __construct(private readonly ReturnableLedgerService $ledger) {}

    /**
     * @return array{balances: list<array<string, mixed>>, total_deposit_held: float, overdue_partners: int}
     */
    public function handle(ListReturnableBalancesQuery $query): array
    {
        $balances = $this->ledger->balances($query->filters, $query->referenceDate);
        $held = '0';
        $late = [];

        foreach ($balances as $balance) {
            $held = Dec::add($held, (string) $balance['deposit_held']);

            if ($balance['overdue_qty'] > 0) {
                $late[$balance['partner_id']] = true;
            }
        }

        return ['balances' => $balances, 'total_deposit_held' => (float) $held, 'overdue_partners' => count($late)];
    }
}
