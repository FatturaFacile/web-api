<?php

declare(strict_types=1);

namespace Modules\PrivateSecurityVigilance\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Collection;
use Illuminate\Database\Eloquent\Relations\HasMany;
use Modules\PrivateSecurityVigilance\Domain\Enums\AvailabilityStatus;
use Modules\PrivateSecurityVigilance\Domain\Enums\JurisdictionProfile;
use Modules\PrivateSecurityVigilance\Domain\Enums\QualificationType;

/**
 * Security guard (GPG or unarmed).
 *
 * @property string|null $user_id
 * @property string|null $employee_id
 * @property string $badge_number
 * @property string $full_name
 * @property QualificationType $qualification
 * @property JurisdictionProfile $jurisdiction_profile
 * @property string|null $weapon_serial
 * @property string|null $weapon_caliber
 * @property string|null $radio_terminal_id
 * @property AvailabilityStatus $availability_status
 * @property bool $is_active
 * @property Collection<int, FirearmLicense> $licenses
 */
final class SecurityGuard extends BaseEnterpriseModel
{
    protected $table = 'psv_security_guards';

    /**
     * The defaults of the table, so a guard that was just created carries them without being read back.
     *
     * @var array<string, mixed>
     */
    protected $attributes = [
        'availability_status' => 'available',
        'is_active' => true,
    ];

    protected function casts(): array
    {
        return [
            'qualification' => QualificationType::class,
            'jurisdiction_profile' => JurisdictionProfile::class,
            'availability_status' => AvailabilityStatus::class,
            'is_active' => 'boolean',
        ];
    }

    /**
     * @return HasMany<FirearmLicense, $this>
     */
    public function licenses(): HasMany
    {
        return $this->hasMany(FirearmLicense::class, 'security_guard_id');
    }

    /**
     * @return HasMany<GuardShiftSchedule, $this>
     */
    public function shifts(): HasMany
    {
        return $this->hasMany(GuardShiftSchedule::class, 'security_guard_id');
    }
}
