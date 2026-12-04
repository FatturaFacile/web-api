<?php

declare(strict_types=1);

namespace Modules\ReturnableTransportItems\Models;

use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\HasMany;
use Modules\ReturnableTransportItems\Domain\Enums\BillingStatus;
use Modules\ReturnableTransportItems\Domain\Enums\BillingType;
use Modules\ReturnableTransportItems\Domain\Enums\CounterpartyType;

/**
 * Mod 234 (issue #480), table rti_demurrage_billings.
 *
 * @property string $billing_number
 * @property BillingType $billing_type
 * @property CounterpartyType $counterparty_type
 * @property string $counterparty_id
 * @property CarbonInterface $period_start
 * @property CarbonInterface $period_end
 * @property BillingStatus $status
 * @property float $tax_rate
 * @property float $total_amount
 * @property string $currency
 * @property string|null $generated_invoice_id
 * @property string|null $generated_invoice_number
 * @property string|null $approved_by_user_id
 * @property CarbonInterface|null $approved_at
 */
final class RtiDemurrageBilling extends BaseEnterpriseModel
{
    protected $table = 'rti_demurrage_billings';

    protected function casts(): array
    {
        return [
            'billing_type' => BillingType::class,
            'counterparty_type' => CounterpartyType::class,
            'status' => BillingStatus::class,
            'period_start' => 'date',
            'period_end' => 'date',
            'tax_rate' => 'float',
            'total_amount' => 'float',
            'approved_at' => 'datetime',
        ];
    }

    /**
     * @return HasMany<RtiDemurrageBillingLine, $this>
     */
    public function lines(): HasMany
    {
        return $this->hasMany(RtiDemurrageBillingLine::class, 'billing_id');
    }
}
