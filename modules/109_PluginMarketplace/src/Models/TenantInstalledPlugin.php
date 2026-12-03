<?php

declare(strict_types=1);

namespace Modules\PluginMarketplace\Models;

use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Modules\PluginMarketplace\Domain\Enums\CircuitState;

/**
 * A plugin installed by a company: the installed version, the settings encrypted at rest (Laravel encryption), the consented scopes and the circuit
 * breaker state. Every row belongs to one tenant; the TenantScope keeps a company away from the plugins of another.
 *
 * @property string $plugin_id
 * @property string $installed_version
 * @property array<string, mixed>|null $encrypted_settings_json
 * @property bool $is_enabled
 * @property CircuitState $circuit_breaker_state
 * @property int $consecutive_failures
 * @property CarbonInterface|null $circuit_opened_at
 * @property string|null $installed_by_user_id
 * @property list<string>|null $granted_permissions
 * @property CarbonInterface|null $installed_at
 */
final class TenantInstalledPlugin extends BaseEnterpriseModel
{
    protected $table = 'plugin_tenant_installed';

    /** @var list<string> the settings hold secrets of external systems: never written to the audit ledger */
    protected array $auditExclude = ['encrypted_settings_json'];

    /** @var list<string> */
    protected $hidden = ['encrypted_settings_json'];

    protected function casts(): array
    {
        return [
            'encrypted_settings_json' => 'encrypted:array',
            'is_enabled' => 'boolean',
            'circuit_breaker_state' => CircuitState::class,
            'consecutive_failures' => 'integer',
            'circuit_opened_at' => 'datetime',
            'granted_permissions' => 'array',
            'installed_at' => 'datetime',
        ];
    }

    /** @return BelongsTo<MarketplacePluginManifest, $this> */
    public function manifest(): BelongsTo
    {
        return $this->belongsTo(MarketplacePluginManifest::class, 'plugin_id', 'plugin_id');
    }
}
