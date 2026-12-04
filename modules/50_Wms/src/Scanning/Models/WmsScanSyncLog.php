<?php

declare(strict_types=1);

namespace Modules\Wms\Scanning\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Support\Carbon;

/**
 * An event sent from the offline queue of a device. The client event uuid is unique per company: a second delivery of the
 * same event returns the stored result. An event the server could not apply stays as a conflict for a supervisor.
 *
 * @property string $id
 * @property string $tenant_id
 * @property string|null $device_id
 * @property string $device_uid
 * @property string|null $user_id
 * @property string $client_event_uuid
 * @property int $sequence_number
 * @property string $workflow
 * @property string $operation
 * @property array<string, mixed> $payload
 * @property array<string, mixed>|null $result
 * @property string $status
 * @property string|null $conflict_code
 * @property string|null $conflict_message
 * @property Carbon $scanned_at
 * @property Carbon|null $processed_at
 * @property string|null $resolved_by
 * @property Carbon|null $resolved_at
 * @property string|null $resolution
 * @property string|null $resolution_note
 * @property string|null $subject_key What the event writes to (pick line, count of a bin, order...), to find a competing write.
 * @property string|null $auto_resolution_policy The conflict policy that closed the event without a supervisor.
 */
final class WmsScanSyncLog extends BaseEnterpriseModel
{
    protected $table = 'wms_scan_sync_logs';

    protected function casts(): array
    {
        return [
            'sequence_number' => 'integer',
            'payload' => 'array',
            'result' => 'array',
            'scanned_at' => 'datetime',
            'processed_at' => 'datetime',
            'resolved_at' => 'datetime',
        ];
    }
}
