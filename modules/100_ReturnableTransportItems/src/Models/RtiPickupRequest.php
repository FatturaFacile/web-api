<?php

declare(strict_types=1);

namespace Modules\ReturnableTransportItems\Models;

use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Modules\ReturnableTransportItems\Domain\Enums\CounterpartyType;
use Modules\ReturnableTransportItems\Domain\Enums\PickupStatus;

/**
 * Mod 234 (issue #480), table rti_pickup_requests.
 *
 * @property string $request_number
 * @property CounterpartyType $counterparty_type
 * @property string $counterparty_id
 * @property CarbonInterface $requested_pickup_date
 * @property string|null $preferred_time_window
 * @property PickupStatus $status
 * @property list<array<string, mixed>> $items
 * @property string $public_token
 * @property string|null $route_reference
 * @property CarbonInterface|null $scheduled_for
 * @property CarbonInterface|null $completed_at
 * @property string $requested_via
 */
final class RtiPickupRequest extends BaseEnterpriseModel
{
    protected $table = 'rti_pickup_requests';

    protected function casts(): array
    {
        return [
            'counterparty_type' => CounterpartyType::class,
            'status' => PickupStatus::class,
            'requested_pickup_date' => 'date',
            'items' => 'array',
            'scheduled_for' => 'date',
            'completed_at' => 'datetime',
        ];
    }
}
