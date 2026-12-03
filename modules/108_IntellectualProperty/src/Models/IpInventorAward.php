<?php

declare(strict_types=1);

namespace Modules\IntellectualProperty\Models;

use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Modules\IntellectualProperty\Domain\Enums\AwardPaymentStatus;
use Modules\IntellectualProperty\Domain\Enums\AwardRegime;
use Modules\IntellectualProperty\Domain\Enums\InventionCategory;

/**
 * @property string $ip_family_id
 * @property string|null $employee_id
 * @property string|null $external_inventor_name
 * @property string $contribution_percentage
 * @property AwardRegime $legal_regime
 * @property InventionCategory $invention_category
 * @property array<string, mixed>|null $award_calculation_basis
 * @property string $award_amount
 * @property string $currency
 * @property AwardPaymentStatus $payment_status
 * @property CarbonInterface|null $paid_date
 */
final class IpInventorAward extends BaseEnterpriseModel
{
    protected $table = 'ip_inventor_awards';

    /**
     * @return array<string, mixed>
     */
    protected function casts(): array
    {
        return [
            'legal_regime' => AwardRegime::class,
            'invention_category' => InventionCategory::class,
            'payment_status' => AwardPaymentStatus::class,
            'award_calculation_basis' => 'array',
            'contribution_percentage' => 'decimal:2',
            'award_amount' => 'decimal:2',
            'paid_date' => 'date:Y-m-d',
        ];
    }

    /** @return BelongsTo<IpFamily, $this> */
    public function family(): BelongsTo
    {
        return $this->belongsTo(IpFamily::class, 'ip_family_id');
    }
}
