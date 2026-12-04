<?php

declare(strict_types=1);

namespace Modules\IntellectualProperty\Models;

use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Modules\IntellectualProperty\Domain\Enums\AnnuityPaymentStatus;
use Modules\IntellectualProperty\Domain\Enums\FeeType;

/**
 * @property string $ip_national_filing_id
 * @property int $annuity_year_or_cycle
 * @property FeeType $fee_type
 * @property CarbonInterface $due_date
 * @property CarbonInterface $grace_period_end_date
 * @property string $official_fee_amount
 * @property string $attorney_fee_amount
 * @property string $late_surcharge_amount
 * @property string $currency
 * @property CarbonInterface|null $alert_90d_sent_at
 * @property CarbonInterface|null $alert_60d_sent_at
 * @property CarbonInterface|null $alert_30d_sent_at
 * @property AnnuityPaymentStatus $payment_status
 * @property CarbonInterface|null $paid_date
 * @property string|null $expense_invoice_id
 */
final class IpAnnuitySchedule extends BaseEnterpriseModel
{
    protected $table = 'ip_annuity_renewal_schedules';

    /**
     * @return array<string, mixed>
     */
    protected function casts(): array
    {
        return [
            'fee_type' => FeeType::class,
            'payment_status' => AnnuityPaymentStatus::class,
            'due_date' => 'date:Y-m-d',
            'grace_period_end_date' => 'date:Y-m-d',
            'paid_date' => 'date:Y-m-d',
            'official_fee_amount' => 'decimal:2',
            'attorney_fee_amount' => 'decimal:2',
            'late_surcharge_amount' => 'decimal:2',
            'alert_90d_sent_at' => 'datetime',
            'alert_60d_sent_at' => 'datetime',
            'alert_30d_sent_at' => 'datetime',
        ];
    }

    /** @return BelongsTo<IpNationalFiling, $this> */
    public function filing(): BelongsTo
    {
        return $this->belongsTo(IpNationalFiling::class, 'ip_national_filing_id');
    }
}
