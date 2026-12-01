<?php

declare(strict_types=1);

namespace Modules\DangerousGoods\Models;

use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;

/**
 * ADR snapshot stored with a delivery note: points, exemption, mixed loading violation, tunnel code, breakdown by category and the driver / vehicle checks.
 *
 * @property string $delivery_note_id
 * @property string $total_adr_points
 * @property bool $is_1000_points_exempt
 * @property bool $has_mixed_loading_violation
 * @property string|null $restrictive_tunnel_code
 * @property list<array<string, mixed>>|null $category_breakdown_json
 * @property bool|null $driver_adr_valid
 * @property list<array<string, mixed>>|null $adr_validation_warnings_json
 * @property string|null $driver_certificate_id
 * @property string|null $vehicle_profile_id
 * @property CarbonInterface $calculated_at
 */
final class DeliveryNoteAdrSummary extends BaseEnterpriseModel
{
    protected $table = 'delivery_note_adr_summaries';

    protected function casts(): array
    {
        return [
            'total_adr_points' => 'decimal:3',
            'is_1000_points_exempt' => 'boolean',
            'has_mixed_loading_violation' => 'boolean',
            'category_breakdown_json' => 'array',
            'driver_adr_valid' => 'boolean',
            'adr_validation_warnings_json' => 'array',
            'calculated_at' => 'datetime',
        ];
    }
}
