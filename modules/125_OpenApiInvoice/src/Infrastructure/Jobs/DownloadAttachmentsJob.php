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
use Modules\OpenApiInvoice\Application\Services\AttachmentService;
use Modules\OpenApiInvoice\Models\OaiInvoice;

/**
 * Downloads the signed-URL attachments of an invoice into the storage disk before the links expire.
 */
final class DownloadAttachmentsJob implements ShouldQueue
{
    use Dispatchable, InteractsWithQueue, Queueable, SerializesModels;

    public int $tries = 3;

    public function __construct(public readonly string $invoiceId, public readonly string $tenantId)
    {
        if (is_string($queue = config('openapi_invoice.queue')) && $queue !== '') {
            $this->onQueue($queue);
        }
    }

    /**
     * @return list<int>
     */
    public function backoff(): array
    {
        return [60, 600];
    }

    public function handle(TenantContext $tenants, AttachmentService $attachments): void
    {
        $tenant = Tenant::query()->find($this->tenantId);

        if ($tenant === null) {
            return;
        }

        $tenants->runWithTenant($tenant, function () use ($attachments): void {
            $invoice = OaiInvoice::query()->find($this->invoiceId);

            if ($invoice !== null) {
                $attachments->store($invoice);
            }
        });
    }
}
