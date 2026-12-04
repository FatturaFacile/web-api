<?php

declare(strict_types=1);

namespace Modules\OpenApiInvoice\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Support\Carbon;
use Illuminate\Support\Str;
use Modules\OpenApiInvoice\Domain\Enums\ConnectionStatus;
use Modules\OpenApiInvoice\Domain\Enums\OpenApiEnvironment;

/**
 * OpenAPI.com Invoice connection of one company: environment, bearer token and webhook secret (both encrypted at rest).
 *
 * @property bool $is_enabled
 * @property OpenApiEnvironment $environment
 * @property string|null $api_token
 * @property string $webhook_slug
 * @property string|null $webhook_secret
 * @property int $timeout_seconds
 * @property bool $auto_sync_invoices
 * @property list<string>|null $enabled_countries
 * @property ConnectionStatus $connection_status
 * @property Carbon|null $last_connection_tested_at
 * @property int|null $last_connection_latency_ms
 * @property string|null $last_connection_message
 */
final class OaiSetting extends BaseEnterpriseModel
{
    protected $table = 'oai_settings';

    /**
     * Secrets never leave the API in a response or in a log.
     *
     * @var list<string>
     */
    protected $hidden = ['api_token', 'webhook_secret'];

    protected static function booted(): void
    {
        self::creating(static function (self $setting): void {
            if (empty($setting->webhook_slug)) {
                $setting->webhook_slug = Str::lower(Str::random(40));
            }

            if (empty($setting->webhook_secret)) {
                $setting->webhook_secret = Str::random(48);
            }
        });
    }

    protected function casts(): array
    {
        return [
            'is_enabled' => 'boolean',
            'environment' => OpenApiEnvironment::class,
            'api_token' => 'encrypted',
            'webhook_secret' => 'encrypted',
            'timeout_seconds' => 'integer',
            'auto_sync_invoices' => 'boolean',
            'enabled_countries' => 'array',
            'connection_status' => ConnectionStatus::class,
            'last_connection_tested_at' => 'datetime',
            'last_connection_latency_ms' => 'integer',
        ];
    }

    public function webhookPath(): string
    {
        return '/api/v1/webhooks/openapi-invoice/'.$this->webhook_slug;
    }

    public function hasToken(): bool
    {
        return $this->api_token !== null && $this->api_token !== '';
    }

    public function isReady(): bool
    {
        return $this->is_enabled && $this->hasToken();
    }

    public function countryEnabled(string $country): bool
    {
        return in_array($country, $this->enabled_countries ?? ['IT'], true);
    }
}
