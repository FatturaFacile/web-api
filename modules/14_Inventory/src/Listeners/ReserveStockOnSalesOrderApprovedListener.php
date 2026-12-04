<?php

declare(strict_types=1);

namespace Modules\Inventory\Listeners;

use App\Models\Tenant;
use App\Services\Tenancy\TenantContext;
use Illuminate\Contracts\Queue\ShouldQueueAfterCommit;
use Illuminate\Support\Facades\Log;
use Modules\Inventory\Services\AutoReserveSalesOrderService;
use Modules\Invoicing\Events\SalesOrderApprovedEvent;

/**
 * Holds the stock of a sales order when its approval is committed (queued, after commit, so a problem here can never
 * undo or delay the approval). The work is idempotent per order and tolerates partial availability: see
 * AutoReserveSalesOrderService. Disabled with `inventory.auto_reserve_on_approval`.
 */
final class ReserveStockOnSalesOrderApprovedListener implements ShouldQueueAfterCommit
{
    public int $tries = 3;

    /** @var list<int> */
    public array $backoff = [10, 60];

    public function __construct(
        private readonly TenantContext $tenants,
        private readonly AutoReserveSalesOrderService $reservations,
    ) {}

    public function handle(SalesOrderApprovedEvent $event): void
    {
        if (! (bool) config('inventory.auto_reserve_on_approval', true) || $event->tenantId === '') {
            return;
        }

        $tenant = Tenant::query()->find($event->tenantId);

        if ($tenant === null) {
            Log::warning('Sales order approved for an unknown tenant: no stock was reserved.', ['sales_order_id' => $event->salesOrderId]);

            return;
        }

        $this->tenants->runWithTenant($tenant, function () use ($event): void {
            $this->reservations->reserveApproved($event->salesOrderId, $event->approvedBy !== '' ? $event->approvedBy : null, $event->eventId !== '' ? $event->eventId : null);
        });
    }
}
