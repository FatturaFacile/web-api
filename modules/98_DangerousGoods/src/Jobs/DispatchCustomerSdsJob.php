<?php

declare(strict_types=1);

namespace Modules\DangerousGoods\Jobs;

use App\Models\Tenant;
use App\Services\Tenancy\TenantContext;
use Illuminate\Bus\Queueable;
use Illuminate\Contracts\Queue\ShouldQueue;
use Illuminate\Foundation\Bus\Dispatchable;
use Illuminate\Queue\InteractsWithQueue;
use Illuminate\Queue\SerializesModels;
use Modules\DangerousGoods\Application\Services\ReachOpchimSdsDispatchService;
use Modules\DangerousGoods\Models\CustomerSdsDelivery;

/**
 * Sends the mail of one queued ledger row of the safety data sheets.
 */
final class DispatchCustomerSdsJob implements ShouldQueue
{
    use Dispatchable;
    use InteractsWithQueue;
    use Queueable;
    use SerializesModels;

    public int $tries = 3;

    public function __construct(public readonly string $deliveryId, public readonly string $tenantId)
    {
        // The ledger row is written inside the transaction of the document: the mail leaves only once it is committed.
        $this->afterCommit = true;
    }

    public function handle(ReachOpchimSdsDispatchService $dispatcher, TenantContext $context): void
    {
        $tenant = Tenant::query()->find($this->tenantId);

        if ($tenant === null) {
            return;
        }

        $context->runFor($tenant, function () use ($dispatcher): void {
            $delivery = CustomerSdsDelivery::query()->find($this->deliveryId);

            if ($delivery !== null) {
                $dispatcher->send($delivery);
            }
        });
    }
}
