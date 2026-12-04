<?php

declare(strict_types=1);

namespace Modules\Inventory\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Support\Carbon;

/**
 * What the automatic reservation on the approval of a sales order did: one row per order, which is also the
 * idempotency key (an event delivered twice finds the row and does nothing). `lines` keeps, per order line and stocked
 * component, what was open, reserved and short, so a shortfall stays visible after the approval.
 *
 * @property string $id
 * @property string $tenant_id
 * @property string $sales_order_id
 * @property string|null $warehouse_id
 * @property string $status pending, reserved, partial, none, not_required, no_warehouse, skipped, failed
 * @property int $reserved_lines
 * @property int $short_lines
 * @property string $short_quantity
 * @property array<int, array<string, mixed>>|null $lines
 * @property string|null $failure_reason
 * @property string|null $event_id
 * @property int $attempts
 * @property Carbon|null $processed_at
 */
final class SalesOrderAutoReservation extends BaseEnterpriseModel
{
    public const string PENDING = 'pending';

    public const string RESERVED = 'reserved';

    public const string PARTIAL = 'partial';

    public const string NONE = 'none';

    public const string NOT_REQUIRED = 'not_required';

    public const string NO_WAREHOUSE = 'no_warehouse';

    public const string SKIPPED = 'skipped';

    public const string FAILED = 'failed';

    /** Outcomes that end the processing of an order: a replayed event does not touch them again. */
    public const array FINAL = [self::RESERVED, self::PARTIAL, self::NONE, self::NOT_REQUIRED, self::NO_WAREHOUSE, self::SKIPPED];

    protected $table = 'sales_order_auto_reservations';

    protected function casts(): array
    {
        return [
            'reserved_lines' => 'integer',
            'short_lines' => 'integer',
            'short_quantity' => 'decimal:4',
            'lines' => 'array',
            'attempts' => 'integer',
            'processed_at' => 'datetime',
        ];
    }
}
