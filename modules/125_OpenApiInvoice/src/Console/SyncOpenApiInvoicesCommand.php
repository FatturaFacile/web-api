<?php

declare(strict_types=1);

namespace Modules\OpenApiInvoice\Console;

use App\Models\Tenant;
use Illuminate\Console\Command;
use Modules\OpenApiInvoice\Infrastructure\Jobs\SyncInvoicesJob;
use Modules\OpenApiInvoice\Models\OaiSetting;

/**
 * Queues the invoice synchronisation of every company with an enabled OpenAPI.com connection (fallback of the webhooks).
 */
final class SyncOpenApiInvoicesCommand extends Command
{
    protected $signature = 'openapi-invoice:sync {--tenant=* : Limit to these tenants} {--country= : IT, FR, DE or BE}';

    protected $description = 'Queues the synchronisation of the OpenAPI.com invoices of every connected company';

    public function handle(): int
    {
        $enabled = OaiSetting::withoutGlobalScopes()->where('is_enabled', true)->where('auto_sync_invoices', true)->whereNull('deleted_at')->pluck('tenant_id')->filter()->all();

        $tenants = Tenant::query()
            ->where('status', 'active')
            ->where('is_maintenance', false)
            ->whereIn('id', $enabled)
            ->when($this->option('tenant'), fn ($query, $ids) => $query->whereIn('id', $ids))
            ->get();

        $country = $this->option('country') ?: null;

        foreach ($tenants as $tenant) {
            SyncInvoicesJob::dispatch((string) $tenant->id, is_string($country) ? $country : null);
            $this->line("{$tenant->id}: queued");
        }

        return self::SUCCESS;
    }
}
