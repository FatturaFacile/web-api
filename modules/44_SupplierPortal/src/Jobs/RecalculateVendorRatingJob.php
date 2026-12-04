<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\Jobs;

use Illuminate\Bus\Queueable;
use Illuminate\Contracts\Queue\ShouldBeUnique;
use Illuminate\Contracts\Queue\ShouldQueue;
use Illuminate\Foundation\Bus\Dispatchable;
use Illuminate\Queue\InteractsWithQueue;
use Illuminate\Queue\SerializesModels;
use Modules\SupplierPortal\Enums\VendorRatingTrigger;
use Modules\SupplierPortal\Services\VendorRating\VendorRatingSnapshotService;

/**
 * Recalculates the vendor rating of one supplier after a business event (goods receipt, inspection result, non-conformity,
 * compliance change, invoice match). Queued after the commit of the surrounding transaction and unique per company and
 * supplier while a run is waiting, so a burst of receipts costs one recalculation.
 */
final class RecalculateVendorRatingJob implements ShouldBeUnique, ShouldQueue
{
    use Dispatchable, InteractsWithQueue, Queueable, SerializesModels;

    /**
     * Seconds a pending recalculation of the same supplier absorbs further requests.
     */
    public int $uniqueFor = 120;

    public int $tries = 3;

    public function __construct(
        public readonly string $tenantId,
        public readonly string $supplierId,
        public readonly string $trigger = 'EVENT',
    ) {
        $this->afterCommit();
    }

    public function uniqueId(): string
    {
        return $this->tenantId.':'.$this->supplierId.':'.$this->trigger;
    }

    public function handle(VendorRatingSnapshotService $snapshots): void
    {
        $trigger = VendorRatingTrigger::tryFrom($this->trigger) ?? VendorRatingTrigger::Event;

        $snapshots->capture($this->tenantId, $this->supplierId, $trigger, null, $trigger === VendorRatingTrigger::Manual);
    }
}
