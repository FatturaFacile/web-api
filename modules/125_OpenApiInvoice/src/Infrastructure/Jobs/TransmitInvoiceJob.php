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
use Modules\OpenApiInvoice\Application\Services\InvoiceService;
use Modules\OpenApiInvoice\Domain\Exceptions\OpenApiGatewayException;
use Modules\OpenApiInvoice\Domain\Exceptions\OpenApiInvoiceException;
use Modules\OpenApiInvoice\Models\OaiInvoice;
use Throwable;

/**
 * Transmits one queued invoice. Transient errors (HTTP 429, 5xx, network) are retried with the backoff of
 * config/openapi_invoice.php; a final refusal marks the invoice FAILED at once; when the attempts run out it is FAILED too and can
 * be retried by hand.
 */
final class TransmitInvoiceJob implements ShouldQueue
{
    use Dispatchable, InteractsWithQueue, Queueable, SerializesModels;

    public int $tries;

    public function __construct(public readonly string $invoiceId, public readonly string $tenantId)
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

    public function handle(TenantContext $tenants, InvoiceService $invoices): void
    {
        $tenant = Tenant::query()->find($this->tenantId);

        if ($tenant === null) {
            return;
        }

        $tenants->runWithTenant($tenant, function () use ($invoices): void {
            $invoice = OaiInvoice::query()->find($this->invoiceId);

            if ($invoice === null) {
                return;
            }

            try {
                $invoices->transmit($invoice);
            } catch (OpenApiGatewayException $e) {
                // A final refusal is already recorded on the invoice (FAILED): another attempt would be refused again.
                if ($e->isTransient()) {
                    throw $e;
                }
            } catch (OpenApiInvoiceException $e) {
                if ($e->httpStatus() === 409) {
                    // The connection is not usable (disabled, no token): not a reason to hammer the queue.
                    $invoices->markFailed($invoice, $e->errorCode(), $e->getMessage());

                    return;
                }

                throw $e;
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
            $invoice = OaiInvoice::query()->find($this->invoiceId);

            if ($invoice !== null && $invoice->remote_id === null && $invoice->state->value !== 'FAILED') {
                app(InvoiceService::class)->markFailed($invoice, 'retries_exhausted', $exception->getMessage());
            }
        });
    }
}
