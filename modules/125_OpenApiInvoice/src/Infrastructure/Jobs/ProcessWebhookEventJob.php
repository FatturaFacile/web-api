<?php

declare(strict_types=1);

namespace Modules\OpenApiInvoice\Infrastructure\Jobs;

use App\Models\Tenant;
use App\Services\Tenancy\TenantContext;
use Illuminate\Bus\Queueable;
use Illuminate\Contracts\Queue\ShouldQueue;
use Illuminate\Foundation\Bus\Dispatchable;
use Illuminate\Queue\InteractsWithQueue;
use Illuminate\Queue\SerializesModels;
use Modules\OpenApiInvoice\Application\Services\WebhookService;
use Modules\OpenApiInvoice\Models\OaiWebhookEvent;

/**
 * Applies one stored callback to the invoices and receipts. A failure is kept on the event and retried with backoff.
 */
final class ProcessWebhookEventJob implements ShouldQueue
{
    use Dispatchable, InteractsWithQueue, Queueable, SerializesModels;

    public int $tries;

    public function __construct(public readonly string $eventId, public readonly string $tenantId)
    {
        $this->tries = count((array) config('openapi_invoice.job_backoff_seconds', [30])) + 1;

        if (is_string($queue = config('openapi_invoice.queue')) && $queue !== '') {
            $this->onQueue($queue);
        }
    }

    /**
     * @return list<int>
     */
    public function backoff(): array
    {
        return array_values(array_map('intval', (array) config('openapi_invoice.job_backoff_seconds', [30])));
    }

    public function handle(TenantContext $tenants, WebhookService $webhooks): void
    {
        $tenant = Tenant::query()->find($this->tenantId);

        if ($tenant === null) {
            return;
        }

        $tenants->runWithTenant($tenant, function () use ($webhooks): void {
            $event = OaiWebhookEvent::query()->find($this->eventId);

            if ($event !== null) {
                $webhooks->process($event);
            }
        });
    }
}
