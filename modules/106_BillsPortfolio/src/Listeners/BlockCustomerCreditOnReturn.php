<?php

declare(strict_types=1);

namespace Modules\BillsPortfolio\Listeners;

use Modules\BillsPortfolio\Application\Services\CreditHoldService;
use Modules\BillsPortfolio\Events\EffectReturned;
use Modules\BillsPortfolio\Models\ProtestDossier;

/**
 * An unpaid or protested effect blocks the commercial credit of the customer at once (Mod 028); a recall does not.
 */
final readonly class BlockCustomerCreditOnReturn
{
    public function __construct(private CreditHoldService $holds) {}

    public function handle(EffectReturned $event): void
    {
        if (! $event->kind->blocksCredit() || $event->customerId === null) {
            return;
        }

        $this->holds->block($event->tenantId, $event->customerId, __('bills_portfolio.messages.credit_hold_reason', ['kind' => __('bills_portfolio.dossier_kinds.'.$event->kind->value), 'amount' => $event->amount, 'date' => $event->eventDate]));
        ProtestDossier::query()->whereKey($event->dossierId)->update(['credit_block_applied' => true]);
    }
}
