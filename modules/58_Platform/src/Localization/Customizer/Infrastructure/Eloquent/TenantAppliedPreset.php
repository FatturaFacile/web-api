<?php

declare(strict_types=1);

namespace Modules\Platform\Localization\Customizer\Infrastructure\Eloquent;

use Carbon\CarbonInterface;
use Enterprise\MultiTenant\Concerns\BelongsToTenant;
use Illuminate\Database\Eloquent\Concerns\HasUuids;
use Illuminate\Database\Eloquent\Model;

/**
 * Audit of a preset applied to a tenant: the keys it supplies, the keys skipped because the tenant had customised them, and the
 * manual texts an overwriting application removed (restored by the rollback unless the tenant edited the key again).
 *
 * @property string $id
 * @property string $tenant_id
 * @property string $preset_id
 * @property string $vertical_code
 * @property string|null $applied_by_user_id
 * @property bool $overwrite_manual_overrides
 * @property array<string, list<string>> $applied_keys_json
 * @property array<string, list<string>> $skipped_keys_json
 * @property array<string, array<string, string>> $overwritten_overrides_json
 * @property string $preset_version_hash
 * @property CarbonInterface $applied_at
 * @property CarbonInterface|null $rolled_back_at
 * @property string|null $rolled_back_by_user_id
 */
final class TenantAppliedPreset extends Model
{
    use BelongsToTenant, HasUuids;

    protected $table = 'tenant_applied_presets';

    protected $guarded = ['id'];

    protected function casts(): array
    {
        return [
            'overwrite_manual_overrides' => 'boolean',
            'applied_keys_json' => 'array',
            'skipped_keys_json' => 'array',
            'overwritten_overrides_json' => 'array',
            'applied_at' => 'datetime',
            'rolled_back_at' => 'datetime',
        ];
    }

    public function isActive(): bool
    {
        return $this->rolled_back_at === null;
    }
}
