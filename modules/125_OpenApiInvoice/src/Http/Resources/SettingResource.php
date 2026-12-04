<?php

declare(strict_types=1);

namespace Modules\OpenApiInvoice\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\OpenApiInvoice\Models\OaiSetting;

/**
 * @mixin OaiSetting
 */
final class SettingResource extends JsonResource
{
    /**
     * @param  string|null  $plainWebhookSecret  shown once, right after it was rotated
     */
    public function __construct($resource, private readonly ?string $plainWebhookSecret = null)
    {
        parent::__construct($resource);
    }

    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'is_enabled' => $this->is_enabled,
            'environment' => $this->environment->value,
            'base_url' => $this->environment->baseUrl(),
            // The token is write-only: the client only learns whether one is stored.
            'has_api_token' => $this->hasToken(),
            'timeout_seconds' => $this->timeout_seconds,
            'auto_sync_invoices' => $this->auto_sync_invoices,
            'enabled_countries' => $this->enabled_countries ?? ['IT'],
            'webhook_url' => url($this->webhookPath()),
            'webhook_secret' => $this->plainWebhookSecret,
            'connection_status' => $this->connection_status->value,
            'last_connection_tested_at' => $this->last_connection_tested_at?->toIso8601String(),
            'last_connection_latency_ms' => $this->last_connection_latency_ms,
            'last_connection_message' => $this->last_connection_message,
        ];
    }
}
