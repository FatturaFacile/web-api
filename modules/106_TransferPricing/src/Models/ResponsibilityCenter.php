<?php

declare(strict_types=1);

namespace Modules\TransferPricing\Models;

use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Database\Eloquent\Relations\HasMany;
use Modules\TransferPricing\Domain\Enums\CenterType;
use Modules\TransferPricing\Domain\Enums\InternalPricingRule;

/**
 * Node of the responsibility center tree (cost, revenue, profit or investment center).
 *
 * @property string|null $parent_id
 * @property string|null $company_id
 * @property string|null $analytical_cost_center_id
 * @property string $code
 * @property string $name
 * @property string|null $description
 * @property CenterType $center_type
 * @property string|null $manager_user_id
 * @property string|null $manager_name
 * @property string $currency
 * @property string $invested_capital
 * @property InternalPricingRule $internal_transfer_pricing_rule
 * @property string $internal_markup_pct
 * @property bool $is_active
 * @property CarbonInterface|null $valid_from
 * @property CarbonInterface|null $valid_to
 */
final class ResponsibilityCenter extends BaseEnterpriseModel
{
    protected $table = 'rc_responsibility_centers';

    protected function casts(): array
    {
        return [
            'center_type' => CenterType::class,
            'internal_transfer_pricing_rule' => InternalPricingRule::class,
            'invested_capital' => 'decimal:2',
            'internal_markup_pct' => 'decimal:4',
            'is_active' => 'boolean',
            'valid_from' => 'date',
            'valid_to' => 'date',
        ];
    }

    /** @return BelongsTo<self, $this> */
    public function parent(): BelongsTo
    {
        return $this->belongsTo(self::class, 'parent_id');
    }

    /** @return HasMany<self, $this> */
    public function children(): HasMany
    {
        return $this->hasMany(self::class, 'parent_id');
    }
}
