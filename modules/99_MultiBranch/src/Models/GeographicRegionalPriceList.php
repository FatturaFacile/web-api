<?php

declare(strict_types=1);

namespace Modules\MultiBranch\Models;

use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\HasMany;
use Modules\MultiBranch\Domain\Enums\SurchargeType;

/**
 * Price list of a canton, region or branch: the price of the base price list adjusted by a signed percentage, specific item prices and a transport zone
 * surcharge.
 *
 * @property string $code
 * @property string $name
 * @property string $currency_code
 * @property string|null $base_price_list_id
 * @property array<string, mixed>|null $region_canton_or_branch_list
 * @property float $regional_markup_or_discount_pct
 * @property SurchargeType $transport_zone_surcharge_type
 * @property float $transport_zone_surcharge_value
 * @property list<array{up_to_kg: float|int|string|null, amount: float|int|string}>|null $transport_zone_weight_tiers
 * @property int $priority
 * @property CarbonInterface|null $valid_from
 * @property CarbonInterface|null $valid_to
 * @property bool $is_active
 * @property string|null $created_by
 */
final class GeographicRegionalPriceList extends BaseEnterpriseModel
{
    protected $table = 'geographic_regional_price_lists';

    protected function casts(): array
    {
        return [
            'region_canton_or_branch_list' => 'array',
            'regional_markup_or_discount_pct' => 'float',
            'transport_zone_surcharge_type' => SurchargeType::class,
            'transport_zone_surcharge_value' => 'float',
            'transport_zone_weight_tiers' => 'array',
            'priority' => 'integer',
            'valid_from' => 'date:Y-m-d',
            'valid_to' => 'date:Y-m-d',
            'is_active' => 'boolean',
        ];
    }

    /**
     * @return HasMany<GeographicPriceListItemOverride, $this>
     */
    public function overrides(): HasMany
    {
        return $this->hasMany(GeographicPriceListItemOverride::class, 'geo_price_list_id');
    }
}
