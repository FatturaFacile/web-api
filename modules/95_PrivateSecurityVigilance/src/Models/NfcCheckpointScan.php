<?php

declare(strict_types=1);

namespace Modules\PrivateSecurityVigilance\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Support\Carbon;
use Modules\PrivateSecurityVigilance\Domain\Enums\ScanStatus;
use Modules\PrivateSecurityVigilance\Domain\Exceptions\PrivateSecurityException;

/**
 * Append-only log of the NFC checkpoint scans: a scan is never changed or deleted.
 *
 * @property string $patrol_tour_id
 * @property string $guard_shift_schedule_id
 * @property string $patrol_tour_checkpoint_id
 * @property string $security_guard_id
 * @property string|null $client_reference
 * @property string|null $scanned_nfc_uid
 * @property Carbon|null $scanned_at
 * @property Carbon|null $synced_at
 * @property float|null $latitude
 * @property float|null $longitude
 * @property float|null $gps_distance_meters
 * @property bool $sequence_valid
 * @property bool $within_time_window
 * @property ScanStatus $scan_status
 * @property string|null $anomaly_notes
 * @property string|null $photo_evidence_path
 * @property PatrolTourCheckpoint|null $checkpoint
 * @property SecurityGuard|null $securityGuard
 */
final class NfcCheckpointScan extends BaseEnterpriseModel
{
    protected $table = 'psv_nfc_checkpoint_scans';

    /**
     * The scan log is evidence: a stored scan can be neither changed nor deleted.
     */
    protected static function booted(): void
    {
        self::updating(static function (): never {
            throw PrivateSecurityException::because('scan_log_is_immutable', [], 409);
        });
        self::deleting(static function (): never {
            throw PrivateSecurityException::because('scan_log_is_immutable', [], 409);
        });
    }

    protected function casts(): array
    {
        return [
            'scan_status' => ScanStatus::class,
            'scanned_at' => 'datetime',
            'synced_at' => 'datetime',
            'latitude' => 'float',
            'longitude' => 'float',
            'gps_distance_meters' => 'float',
            'sequence_valid' => 'boolean',
            'within_time_window' => 'boolean',
        ];
    }

    /**
     * @return BelongsTo<PatrolTourCheckpoint, $this>
     */
    public function checkpoint(): BelongsTo
    {
        return $this->belongsTo(PatrolTourCheckpoint::class, 'patrol_tour_checkpoint_id');
    }

    /**
     * @return BelongsTo<GuardShiftSchedule, $this>
     */
    public function shift(): BelongsTo
    {
        return $this->belongsTo(GuardShiftSchedule::class, 'guard_shift_schedule_id');
    }

    /**
     * @return BelongsTo<SecurityGuard, $this>
     */
    public function securityGuard(): BelongsTo
    {
        return $this->belongsTo(SecurityGuard::class, 'security_guard_id');
    }
}
