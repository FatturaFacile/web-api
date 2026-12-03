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
use Modules\OmnichannelMessaging\Application\Services\DeliveryStatusUpdater;
use Modules\OmnichannelMessaging\Application\Services\FallbackEngine;
use Modules\OmnichannelMessaging\Application\Services\MessageSender;
use Modules\OmnichannelMessaging\Domain\Enums\DeliveryStatus;
use Modules\OmnichannelMessaging\Models\MessageDeliveryLog;
use Throwable;

/**
 * Sends one queued message through its gateway in the context of its company. A temporary provider error releases the job for another attempt;
 * a permanent failure marks the message failed and, for transactional messages, asks the fallback engine for an SMS at once.
 */
final class SendOmnichannelMessageJob implements ShouldQueue
{
    use Dispatchable, InteractsWithQueue, Queueable, SerializesModels;

    public int $tries = 4;

    public function __construct(public readonly string $tenantId, public readonly string $logId) {}

    /**
     * @return list<int>
     */
    public function backoff(): array
    {
        return [30, 120, 600];
    }

    public function handle(TenantContext $context, MessageSender $sender, FallbackEngine $fallback): void
    {
        $tenant = Tenant::query()->find($this->tenantId);

        if ($tenant === null) {
            return;
        }

        $context->runWithTenant($tenant, function () use ($sender, $fallback): void {
            $log = MessageDeliveryLog::query()->with(['account', 'thread'])->find($this->logId);

            if ($log === null) {
                return;
            }

            $outcome = $sender->send($log);

            if ($outcome === MessageSender::Retry) {
                if ($this->attempts() < $this->tries) {
                    $this->release($this->backoff()[min($this->attempts() - 1, 2)]);

                    return;
                }

                $outcome = $sender->fail($log, 'gateway_unavailable');
            }

            if ($outcome === MessageSender::Failed) {
                $fallback->evaluate($log->refresh());
            }
        });
    }

    public function failed(Throwable $exception): void
    {
        $tenant = Tenant::query()->find($this->tenantId);

        if ($tenant === null) {
            return;
        }

        app(TenantContext::class)->runWithTenant($tenant, function () use ($exception): void {
            $log = MessageDeliveryLog::query()->find($this->logId);

            if ($log !== null && $log->delivery_status === DeliveryStatus::Queued) {
                app(DeliveryStatusUpdater::class)->apply($log, DeliveryStatus::Failed, null, mb_substr($exception->getMessage(), 0, 500));
            }
        });
    }
}
