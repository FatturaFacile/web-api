<?php

declare(strict_types=1);

namespace Modules\PluginMarketplace\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\PluginMarketplace\Application\Queries\CatalogPluginView;
use Modules\PluginMarketplace\Domain\Enums\PluginPermission;
use Modules\PluginMarketplace\Domain\ValueObjects\PluginIdentity;

/**
 * @mixin CatalogPluginView
 */
final class CatalogPluginResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        $manifest = $this->manifest;
        $entryPoints = $manifest->entry_points_json;
        $installed = $this->installed;

        return [
            'plugin_id' => $manifest->plugin_id,
            'name' => $manifest->name,
            'description' => $manifest->description,
            'version' => $manifest->version,
            'author' => $manifest->author,
            'license' => $manifest->license,
            'category' => $manifest->category,
            'min_core_version' => $manifest->min_core_version,
            'max_core_version' => $manifest->max_core_version,
            'is_verified' => $manifest->is_verified,
            'package_sha256' => $manifest->package_sha256,
            'signing_key_fingerprint' => substr(hash('sha256', $manifest->signature_public_key), 0, 16),
            'i18n_prefix' => PluginIdentity::translationPrefix($manifest->plugin_id),
            'required_permissions' => array_map(static fn (string $scope): array => [
                'scope' => $scope,
                'risk' => PluginPermission::tryFrom($scope)?->risk()->value ?? 'high',
            ], $manifest->required_permissions),
            'allowed_outbound_domains' => $manifest->allowed_outbound_domains,
            'extension_points' => $this->declared($entryPoints, 'extension_points', 'point'),
            'hooks' => $this->declared($entryPoints, 'hooks', 'event'),
            'ui_slots' => $this->declared($entryPoints, 'ui_slots', 'slot'),
            'has_migrations' => ! empty($entryPoints['migrations']),
            'locales' => array_keys((array) ($entryPoints['localization'] ?? [])),
            'config_schema' => $manifest->config_schema_json,
            'readme' => $this->when($request->route('pluginId') !== null, $manifest->readme),
            'installed' => $installed === null ? null : [
                'id' => (string) $installed->id,
                'installed_version' => $installed->installed_version,
                'is_enabled' => $installed->is_enabled,
                'circuit_breaker_state' => $installed->circuit_breaker_state->value,
            ],
            'update_available' => $this->updateAvailable,
        ];
    }

    /**
     * @param  array<string, mixed>  $entryPoints
     * @return list<string>
     */
    private function declared(array $entryPoints, string $list, string $field): array
    {
        $names = [];

        foreach ((array) ($entryPoints[$list] ?? []) as $entry) {
            if (is_array($entry) && is_string($entry[$field] ?? null)) {
                $names[] = $entry[$field];
            }
        }

        return array_values(array_unique($names));
    }
}
