<?php

declare(strict_types=1);

namespace Modules\PluginMarketplace\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\PluginMarketplace\Application\Queries\InstalledPluginView;
use Modules\PluginMarketplace\Domain\Enums\CircuitState;
use Modules\PluginMarketplace\Domain\ValueObjects\PluginIdentity;

/**
 * An installed plugin for the management screens: secrets are masked, never returned.
 *
 * @mixin InstalledPluginView
 */
final class InstalledPluginResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        $installed = $this->installed;
        $manifest = $this->manifest;

        return [
            'id' => (string) $installed->id,
            'plugin_id' => $installed->plugin_id,
            'name' => $manifest?->name,
            'category' => $manifest?->category,
            'is_verified' => $manifest !== null && $manifest->is_verified,
            'i18n_prefix' => PluginIdentity::translationPrefix($installed->plugin_id),
            'installed_version' => $installed->installed_version,
            'catalog_version' => $manifest?->version,
            'update_available' => $this->updateAvailable,
            'is_enabled' => $installed->is_enabled,
            'circuit_breaker_state' => $installed->circuit_breaker_state->value,
            'health' => match ($installed->circuit_breaker_state) {
                CircuitState::Closed => 'healthy',
                CircuitState::HalfOpen => 'recovering',
                CircuitState::Open => 'tripped',
            },
            'consecutive_failures' => $installed->consecutive_failures,
            'circuit_opened_at' => $installed->circuit_opened_at?->toIso8601String(),
            'installed_at' => $installed->installed_at?->toIso8601String(),
            'granted_permissions' => $installed->granted_permissions ?? [],
            'allowed_outbound_domains' => $manifest === null ? [] : $manifest->allowed_outbound_domains,
            'config_schema' => $manifest?->config_schema_json,
            'settings' => $this->maskedSettings,
        ];
    }
}
