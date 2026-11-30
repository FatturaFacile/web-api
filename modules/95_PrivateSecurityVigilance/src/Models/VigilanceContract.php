<?php

declare(strict_types=1);

namespace Modules\PrivateSecurityVigilance\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Database\Eloquent\Relations\HasMany;
use Illuminate\Support\Carbon;
use Modules\PrivateSecurityVigilance\Domain\Enums\BillingCycle;
use Modules\PrivateSecurityVigilance\Domain\Enums\ContractStatus;
use Modules\PrivateSecurityVigilance\Domain\Enums\ServiceCategory;

/**
 * Vigilance service contract: recurring fee, callout allowance and SLA.
 *
 * @property string $contract_code
 * @property string $customer_id
 * @property string|null $customer_name
 * @property string|null $site_id
 * @property ServiceCategory $service_category
 * @property Carbon $start_date
 * @property Carbon|null $end_date
 * @property BillingCycle $billing_cycle
 * @property string $recurring_fee_amount
 * @property string $currency
 * @property string $vat_rate
 * @property int $included_free_callouts_per_period
 * @property string $extra_callout_unit_price
 * @property string $false_alarm_surcharge_amount
 * @property int $sla_target_minutes
 * @property ContractStatus $status
 * @property Site|null $site
 */
final class VigilanceContract extends BaseEnterpriseModel
{
    protected $table = 'psv_vigilance_contracts';

    protected function casts(): array
    {
        return [
            'service_category' => ServiceCategory::class,
            'billing_cycle' => BillingCycle::class,
            'status' => ContractStatus::class,
            'start_date' => 'date',
            'end_date' => 'date',
            'recurring_fee_amount' => 'decimal:2',
            'vat_rate' => 'decimal:2',
            'extra_callout_unit_price' => 'decimal:2',
            'false_alarm_surcharge_amount' => 'decimal:2',
            'included_free_callouts_per_period' => 'integer',
            'sla_target_minutes' => 'integer',
        ];
    }

    /**
     * @return BelongsTo<Site, $this>
     */
    public function site(): BelongsTo
    {
        return $this->belongsTo(Site::class, 'site_id');
    }

    /**
     * @return HasMany<AlarmIntervention, $this>
     */
    public function interventions(): HasMany
    {
        return $this->hasMany(AlarmIntervention::class, 'vigilance_contract_id');
    }
}
