<?php

declare(strict_types=1);

namespace Modules\PlatformScalability\Services;

use App\Models\Contact;
use App\Models\Invoice;
use App\Models\Product;
use Modules\PlatformScalability\Support\TenantCache;

/**
 * Dashboard aggregations of the tenant, cached in the "dashboard" group: rebuilt by one request at a time (stampede lock) and dropped as soon as a
 * contact, product or invoice of the tenant is written (CacheInvalidationObserver).
 */
final class CachedAggregates
{
    public function __construct(private readonly TenantCache $cache) {}

    /**
     * @return array{contacts: int, products: int, invoices: int, invoiced_last_12_months: string, generated_at: string}
     */
    public function dashboardKpis(string $tenantId): array
    {
        /** @var array{contacts: int, products: int, invoices: int, invoiced_last_12_months: string, generated_at: string} */
        return $this->cache->remember($tenantId, 'dashboard', 'kpis', static fn (): array => [
            'contacts' => Contact::query()->count(),
            'products' => Product::query()->count(),
            'invoices' => Invoice::query()->count(),
            'invoiced_last_12_months' => number_format((float) Invoice::query()->where('date', '>=', now()->subMonths(12)->toDateString())->sum('total_gross'), 2, '.', ''),
            'generated_at' => now()->toIso8601String(),
        ]);
    }
}
