<?php

declare(strict_types=1);

namespace Modules\ReturnableTransportItems\Models;

use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Modules\ReturnableTransportItems\Domain\Enums\CounterpartyType;
use Modules\ReturnableTransportItems\Domain\Enums\DepositEntryType;

/**
 * One line of the deposit ledger: a deposit charged at a shipment, refunded at the return of the containers or forfeited when they
 * are declared lost (then it is part of the price of the sale and carries the ordinary VAT rate).
 *
 * @property string $entry_number
 * @property DepositEntryType $entry_type
 * @property string $rti_container_type_id
 * @property string|null $movement_id
 * @property string|null $settles_entry_id
 * @property CounterpartyType $counterparty_type
 * @property string $counterparty_id
 * @property float $quantity
 * @property float $unit_amount
 * @property float $amount
 * @property string $currency
 * @property string|null $vat_regime
 * @property string|null $vat_nature
 * @property float $vat_rate
 * @property float $vat_amount
 * @property CarbonInterface $entry_date
 * @property string|null $billing_id
 * @property string|null $notes
 * @property RtiContainerType|null $type
 */
final class RtiDepositEntry extends BaseEnterpriseModel
{
    protected $table = 'rti_deposit_entries';

    protected function casts(): array
    {
        return [
            'entry_type' => DepositEntryType::class,
            'counterparty_type' => CounterpartyType::class,
            'quantity' => 'float',
            'unit_amount' => 'float',
            'amount' => 'float',
            'vat_rate' => 'float',
            'vat_amount' => 'float',
            'entry_date' => 'date',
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
