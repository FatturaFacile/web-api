<?php

declare(strict_types=1);

namespace Modules\BillsPortfolio\Listeners;

use Modules\BillsPortfolio\Events\EffectReturned;
use Modules\CollectionRemittances\Application\Services\CreditRatingService;

/**
 * An unpaid or protested effect lowers the collection rating of the customer (the rating of the collection remittances, Mod 146).
 */
final readonly class RecordCollectionRatingOnReturn
{
    public function __construct(private CreditRatingService $ratings) {}

    public function handle(EffectReturned $event): void
    {
        if (! $event->kind->blocksCredit() || $event->customerId === null) {
            return;
        }

        $this->ratings->recordUnpaid($event->customerId, $event->amount, true, $event->eventDate);
    }
}
