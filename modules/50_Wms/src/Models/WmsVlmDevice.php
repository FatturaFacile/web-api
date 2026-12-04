<?php

declare(strict_types=1);

namespace Modules\Wms\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Database\Eloquent\Relations\HasMany;
use Illuminate\Support\Carbon;
use Modules\Inventory\Models\Warehouse;
use Modules\Inventory\Models\WarehouseZone;

/**
 * A vertical lift module (Modula, Kardex, Hänel) that serves a warehouse zone. Pick tasks of that zone are sent to it as tray
 * requests; the endpoint, the gateway token and the callback secret are the device's own.
 *
 * @property string $id
 * @property string $tenant_id
 * @property string $warehouse_id
 * @property string|null $warehouse_zone_id
 * @property string $code
 * @property string $name
 * @property string $vendor
 * @property string|null $endpoint_url
 * @property string|null $auth_token
 * @property string|null $callback_secret
 * @property string $status
 * @property bool $is_active
 * @property array<string, mixed>|null $settings
 * @property Carbon|null $last_seen_at
 * @property string|null $last_error
 * @property string|null $notes
 */
final class WmsVlmDevice extends BaseEnterpriseModel
{
    protected $table = 'wms_vlm_devices';

    /** @var list<string> */
    protected $hidden = ['auth_token', 'callback_secret'];

    protected function casts(): array
    {
        return [
            'auth_token' => 'encrypted',
            'callback_secret' => 'encrypted',
            'is_active' => 'boolean',
            'settings' => 'array',
            'last_seen_at' => 'datetime',
        ];
    }

    /**
     * @return BelongsTo<Warehouse, $this>
     */
    public function warehouse(): BelongsTo
    {
        return $this->belongsTo(Warehouse::class, 'warehouse_id');
    }

    /**
     * @return BelongsTo<WarehouseZone, $this>
     */
    public function zone(): BelongsTo
    {
        return $this->belongsTo(WarehouseZone::class, 'warehouse_zone_id');
    }

    /**
     * @return HasMany<WmsVlmRequest, $this>
     */
    public function requests(): HasMany
    {
        return $this->hasMany(WmsVlmRequest::class, 'vlm_device_id');
    }
}
