<?php

declare(strict_types=1);

namespace Modules\ReturnableTransportItems\Models;

use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Modules\ReturnableTransportItems\Domain\Enums\CounterpartyType;

/**
 * Mod 234 (issue #480), table rti_customer_custody_balances.
 *
 * @property CounterpartyType $counterparty_type
 * @property string $counterparty_id
 * @property string $rti_container_type_id
 * @property float $quantity_in_custody
 * @property int $serialized_units_count
 * @property float $overdue_quantity
 * @property float $accrued_unbilled_demurrage
 * @property CarbonInterface|null $last_movement_at
 * @property CarbonInterface|null $last_statement_sent_at
 */
final class RtiCustodyBalance extends BaseEnterpriseModel
{
    protected $table = 'rti_customer_custody_balances';

    protected function casts(): array
    {
        return [
            'counterparty_type' => CounterpartyType::class,
            'quantity_in_custody' => 'float',
            'serialized_units_count' => 'integer',
            'overdue_quantity' => 'float',
            'accrued_unbilled_demurrage' => 'float',
            'last_movement_at' => 'datetime',
            'last_statement_sent_at' => 'datetime',
        ];
    }

    /**
     * @return BelongsTo<RtiContainerType, $this>
     */
    public function type(): BelongsTo
    {
        return $this->belongsTo(RtiContainerType::class, 'rti_container_type_id');
    }
}
