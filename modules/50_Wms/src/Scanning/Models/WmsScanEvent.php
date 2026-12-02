<?php

declare(strict_types=1);

namespace Modules\Wms\Scanning\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Support\Carbon;

/**
 * One scan as the server saw it: the raw string, what it decoded to, the flow and step it belongs to and the feedback that
 * went back to the terminal. Feeds the live activity table of the supervisor console.
 *
 * @property string $id
 * @property string $tenant_id
 * @property string|null $device_id
 * @property string|null $warehouse_id
 * @property string|null $user_id
 * @property string $workflow
 * @property string|null $step
 * @property string $operation
 * @property string|null $raw_scan
 * @property string|null $symbology
 * @property string|null $scan_kind
 * @property string|null $resolved_type
 * @property array<string, mixed>|null $parsed
 * @property string $signal
 * @property string|null $error_code
 * @property string|null $message
 * @property int|null $latency_ms
 * @property string|null $client_event_uuid
 * @property Carbon $scanned_at
 */
final class WmsScanEvent extends BaseEnterpriseModel
{
    protected $table = 'wms_scan_events';

    protected function casts(): array
    {
        return [
            'parsed' => 'array',
            'latency_ms' => 'integer',
            'scanned_at' => 'datetime',
        ];
    }

    /**
     * @return BelongsTo<WmsScannerDevice, $this>
     */
    public function device(): BelongsTo
    {
        return $this->belongsTo(WmsScannerDevice::class, 'device_id');
    }
}
