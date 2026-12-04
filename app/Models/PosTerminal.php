<?php

declare(strict_types=1);

namespace App\Models;

use App\Models\Concerns\BelongsToTenant;
use Illuminate\Database\Eloquent\Concerns\HasUuids;
use Illuminate\Database\Eloquent\Factories\HasFactory;
use Illuminate\Database\Eloquent\Model;
use Illuminate\Database\Eloquent\SoftDeletes;

/**
 * @property string|null $warehouse_id
 * @property string|null $default_price_list_id
 * @property string|null $legal_entity_id
 * @property string|null $fiscal_device_id
 * @property bool $allow_offline_mode
 * @property string|null $jurisdiction
 * @property array<string, mixed>|null $settings_json
 */
class PosTerminal extends Model
{
    use BelongsToTenant, HasFactory, HasUuids, SoftDeletes;

    protected $fillable = [
        'tenant_id',
        'terminal_code',
        'name',
        'hardware_serial',
        'rt_serial_number',
        'is_active',
        'legal_entity_id',
        'warehouse_id',
        'default_price_list_id',
        'fiscal_device_id',
        'allow_offline_mode',
        'jurisdiction',
        'settings_json',
    ];

    protected function casts(): array
    {
        return [
            'is_active' => 'boolean',
            'allow_offline_mode' => 'boolean',
            'settings_json' => 'array',
        ];
    }
}
