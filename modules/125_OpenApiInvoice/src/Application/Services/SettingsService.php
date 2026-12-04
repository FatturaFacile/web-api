<?php

declare(strict_types=1);

namespace Modules\OpenApiInvoice\Application\Services;

use App\Services\Tenancy\TenantContext;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Str;
use Modules\OpenApiInvoice\Application\Ports\OpenApiInvoiceGatewayInterface;
use Modules\OpenApiInvoice\Domain\Enums\ConnectionStatus;
use Modules\OpenApiInvoice\Domain\Enums\OpenApiCountry;
use Modules\OpenApiInvoice\Domain\Enums\OpenApiEnvironment;
use Modules\OpenApiInvoice\Infrastructure\Gateways\OpenApiGatewayFactory;
use Modules\OpenApiInvoice\Models\OaiCompanyConfiguration;
use Modules\OpenApiInvoice\Models\OaiSetting;

/**
 * Connection settings of the active company (environment, token, enabled countries, webhook secret) and the gateway built from them.
 */
final class SettingsService
{
    public function __construct(
        private readonly TenantContext $tenants,
        private readonly OpenApiGatewayFactory $gateways,
    ) {}

    public function current(): ?OaiSetting
    {
        return OaiSetting::query()->first();
    }

    public function currentOrCreate(): OaiSetting
    {
        return $this->current() ?? OaiSetting::query()->create([
            'tenant_id' => $this->tenants->getTenantId(),
            'is_enabled' => false,
            'environment' => OpenApiEnvironment::Sandbox->value,
            'timeout_seconds' => (int) config('openapi_invoice.timeout_seconds', 30),
            'auto_sync_invoices' => true,
            'enabled_countries' => [OpenApiCountry::Italy->value],
            'connection_status' => ConnectionStatus::Unknown->value,
        ]);
    }

    /**
     * @param  array<string, mixed>  $data  is_enabled, environment, api_token (blank keeps the stored one), timeout_seconds, auto_sync_invoices, enabled_countries
     */
    public function update(array $data): OaiSetting
    {
        $setting = $this->currentOrCreate();

        $changes = array_intersect_key($data, array_flip(['is_enabled', 'environment', 'timeout_seconds', 'auto_sync_invoices', 'enabled_countries']));

        if (isset($data['api_token']) && is_string($data['api_token']) && trim($data['api_token']) !== '') {
            $changes['api_token'] = trim($data['api_token']);
        }

        if (isset($changes['enabled_countries'])) {
            $changes['enabled_countries'] = array_values(array_unique((array) $changes['enabled_countries']));
        }

        // Another token or host is another account: the previous connection test says nothing about it.
        $tokenOrHostChanged = isset($changes['api_token']) || (isset($changes['environment']) && $changes['environment'] !== $setting->environment->value);

        if ($tokenOrHostChanged) {
            $changes += ['connection_status' => ConnectionStatus::Unknown->value, 'last_connection_message' => null];
        }

        $setting->fill($changes)->save();

        return $setting->refresh();
    }

    /**
     * Issues a new secret for the callbacks. The configurations must be bound again (the headers of their callbacks carry it).
     */
    public function rotateWebhookSecret(): string
    {
        $setting = $this->currentOrCreate();
        $secret = Str::random(48);

        DB::transaction(function () use ($setting, $secret): void {
            $setting->forceFill(['webhook_secret' => $secret])->save();
            OaiCompanyConfiguration::query()->update(['webhooks_registered_at' => null]);
        });

        return $secret;
    }

    public function gateway(bool $requireEnabled = true): OpenApiInvoiceGatewayInterface
    {
        return $this->gateways->for($this->currentOrCreate(), $requireEnabled);
    }

    public function webhookUrl(OaiSetting $setting): string
    {
        return url($setting->webhookPath());
    }
}
