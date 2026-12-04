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
use Modules\OpenApiInvoice\Application\Services\SettingsService;
use Modules\OpenApiInvoice\Domain\Enums\OpenApiCountry;
use Modules\OpenApiInvoice\Domain\Exceptions\OpenApiGatewayException;

/**
 * Pulls the remote invoice lists of the enabled countries: the passive (incoming) flow and the statuses of what was sent.
 * It is the fallback of the webhooks when a firewall delays or blocks the callbacks. Safe to repeat.
 */
final class SyncInvoicesJob implements ShouldQueue
{
    use Dispatchable, InteractsWithQueue, Queueable, SerializesModels;

    public int $tries = 3;

    /**
     * @param  string|null  $country  restrict to one domain (IT, FR, DE, BE)
     */
    public function __construct(public readonly string $tenantId, public readonly ?string $country = null)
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
        return [60, 300];
    }

    public function handle(TenantContext $tenants, SettingsService $settings, InvoiceService $invoices): void
    {
        $tenant = Tenant::query()->find($this->tenantId);

        if ($tenant === null) {
            return;
        }

        $tenants->runWithTenant($tenant, function () use ($settings, $invoices): void {
            $setting = $settings->current();

            if ($setting === null || ! $setting->isReady()) {
                return;
            }

            $countries = $this->country !== null
                ? [OpenApiCountry::from($this->country)]
                : array_values(array_filter(OpenApiCountry::cases(), static fn (OpenApiCountry $country): bool => $country->hasConfigurations() && $setting->countryEnabled($country->value)));

            foreach ($countries as $country) {
                try {
                    $invoices->sync($country);
                } catch (OpenApiGatewayException $e) {
                    if ($e->isTransient()) {
                        throw $e;
                    }
                }
            }
        });
    }
}
