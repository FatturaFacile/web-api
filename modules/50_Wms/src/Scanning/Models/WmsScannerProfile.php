<?php

declare(strict_types=1);

namespace Modules\Wms\Scanning\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\HasMany;

/**
 * Terminal configuration shared by devices: the intent / SDK settings of a vendor driver, the enabled symbologies, the
 * feedback rules (beep, LED, vibration) and the keyboard wedge settings of browser terminals.
 *
 * @property string $id
 * @property string $tenant_id
 * @property string $code
 * @property string $name
 * @property string $vendor_driver
 * @property string|null $description
 * @property array<string, mixed>|null $config
 * @property list<string>|null $symbologies
 * @property array<string, mixed>|null $feedback_rules
 * @property array<string, mixed>|null $wedge
 * @property string|null $conflict_policy Offline conflict policy of the devices on this profile; null follows the company setting.
 * @property bool $is_default
 * @property bool $is_active
 */
final class WmsScannerProfile extends BaseEnterpriseModel
{
    protected $table = 'wms_scanner_profiles';

    protected function casts(): array
    {
        return [
            'config' => 'array',
            'symbologies' => 'array',
            'feedback_rules' => 'array',
            'wedge' => 'array',
            'is_default' => 'boolean',
            'is_active' => 'boolean',
        ];
    }

    /**
     * @return HasMany<WmsScannerDevice, $this>
     */
    public function devices(): HasMany
    {
        return $this->hasMany(WmsScannerDevice::class, 'profile_id');
    }
}
