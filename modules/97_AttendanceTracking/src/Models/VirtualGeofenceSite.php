<?php

declare(strict_types=1);

namespace Modules\AttendanceTracking\Models;

use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Modules\AttendanceTracking\Domain\ValueObjects\GeofenceSite;

/**
 * An office or client site with its virtual geofence (a centre and a radius), the Wi-Fi networks that also count as presence and the secret of
 * its kiosk terminals (stored as a SHA-256 digest).
 *
 * @property string $name
 * @property string $code
 * @property string|null $address
 * @property string $country_code
 * @property string $latitude
 * @property string $longitude
 * @property int $radius_meters
 * @property list<string>|null $allowed_wifi_ssids
 * @property string|null $kiosk_terminal_token
 * @property CarbonInterface|null $kiosk_token_issued_at
 * @property bool $is_active
 */
final class VirtualGeofenceSite extends BaseEnterpriseModel
{
    protected $table = 'attendance_geofence_sites';

    protected $hidden = ['kiosk_terminal_token'];

    protected function casts(): array
    {
        return [
            'latitude' => 'decimal:7',
            'longitude' => 'decimal:7',
            'radius_meters' => 'integer',
            'allowed_wifi_ssids' => 'array',
            'kiosk_token_issued_at' => 'datetime',
            'is_active' => 'boolean',
        ];
    }

    public function hasKioskToken(): bool
    {
        return $this->kiosk_terminal_token !== null;
    }

    public function snapshot(): GeofenceSite
    {
        return new GeofenceSite($this->id, (float) $this->latitude, (float) $this->longitude, $this->radius_meters, array_values($this->allowed_wifi_ssids ?? []));
    }
}
