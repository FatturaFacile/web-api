<?php

declare(strict_types=1);

namespace Modules\OmnichannelMessaging\Jobs;

use App\Models\Tenant;
use App\Services\Tenancy\TenantContext;
use Illuminate\Bus\Queueable;
use Illuminate\Contracts\Queue\ShouldQueue;
use Illuminate\Foundation\Bus\Dispatchable;
use Illuminate\Queue\InteractsWithQueue;
use Illuminate\Queue\SerializesModels;
use Modules\OmnichannelMessaging\Application\Services\FallbackEngine;
use Modules\OmnichannelMessaging\Models\MessageDeliveryLog;

/**
 * Runs after the fallback delay of the account: when the primary message (WhatsApp or Telegram) failed or is still not delivered, an SMS goes out
 * through the active SMS gateway of the company.
 */
final class EvaluateOmnichannelFallbackJob implements ShouldQueue
{
    use Dispatchable, InteractsWithQueue, Queueable, SerializesModels;

    public int $tries = 3;

    public function __construct(public readonly string $tenantId, public readonly string $logId) {}

    public function handle(TenantContext $context, FallbackEngine $fallback): void
    {
        $tenant = Tenant::query()->find($this->tenantId);

        if ($tenant === null) {
            return;
        }

        $context->runWithTenant($tenant, function () use ($fallback): void {
            $log = MessageDeliveryLog::query()->find($this->logId);

            if ($log !== null) {
                $fallback->evaluate($log);
            }
        });
    }
}
