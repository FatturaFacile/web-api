<?php

declare(strict_types=1);

namespace Database\Seeders;

use App\Models\Product;
use App\Models\Tenant;
use App\Models\User;
use App\Services\Tenancy\TenantContext;
use Illuminate\Database\Seeder;

/**
 * Sample business data for the public demo: it fills the company the published demo administrator lands on after
 * signing in, and their Swiss company with QR-bill invoices, so dashboard and lists are not empty. Run by erp:bootstrap where DEMO_RESET_ENABLED=true.
 */
class PublicDemoSeeder extends Seeder
{
    public const EMAIL = 'admin@demo-group.com';

    /** Test QR-IBAN from the Swiss implementation guidelines, used only where the company has none. */
    private const QR_IBAN = 'CH4431999123000889012';

    public function __construct(private readonly TenantContext $tenantContext) {}

    public function run(): void
    {
        if (app()->isProduction()) {
            $this->command?->warn('PublicDemoSeeder skipped: the application is in production.');

            return;
        }

        $companies = User::where('email', self::EMAIL)->first()?->tenants()->get();
        $landing = $companies?->first();

        if (! $landing instanceof Tenant) {
            $this->command?->warn('PublicDemoSeeder skipped: the demo administrator has no company.');

            return;
        }

        $seeder = app(DemoSeeder::class)->setContainer($this->container);

        if (! $this->isSeeded($landing)) {
            $seeder->fill($landing);
        }

        $swiss = $companies->first(fn (Tenant $tenant): bool => $tenant->country === 'CH' && $tenant->isNot($landing));

        if ($swiss instanceof Tenant && ! $this->isSeeded($swiss)) {
            $this->completeCreditor($swiss);

            $seeder->fillSwiss($swiss);
        }
    }

    /**
     * A QR-bill needs the issuer's QR-IBAN and structured address.
     */
    private function completeCreditor(Tenant $tenant): void
    {
        $settings = $tenant->settings ?? [];
        $settings['preferences']['company'] ??= [
            'address_line_1' => 'Via Esempio 1',
            'address_line_2' => '6900 Lugano',
            'country' => 'CH',
        ];

        $tenant->update(['qr_iban' => $tenant->qr_iban ?: self::QR_IBAN, 'settings' => $settings]);
    }

    private function isSeeded(Tenant $tenant): bool
    {
        return $this->tenantContext->runWithTenant($tenant, fn (): bool => Product::where('sku', 'RIC-001')->exists());
    }
}
