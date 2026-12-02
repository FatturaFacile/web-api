<?php

declare(strict_types=1);

namespace Modules\DynamicMultiCurrencyPricing\Models;

use App\Models\PriceList;
use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Database\Eloquent\Relations\HasMany;
use Illuminate\Database\Eloquent\Relations\HasOne;
use Modules\DynamicMultiCurrencyPricing\Domain\Enums\FxSource;
use Modules\DynamicMultiCurrencyPricing\Domain\Enums\PegSourceType;
use Modules\DynamicMultiCurrencyPricing\Domain\Enums\PricingCurrency;

/**
 * Price list in a target currency, pegged to a base price list or to the purchase / standard cost through an FX rate, a markup and a rounding
 * profile, with a minimum margin and the FX adjustment clause of the quote PDF.
 *
 * @property string $code
 * @property string|null $name_key
 * @property string|null $name
 * @property string|null $base_price_list_id
 * @property PegSourceType $peg_source_type
 * @property PricingCurrency $base_currency
 * @property PricingCurrency $target_currency
 * @property string $pegged_fx_rate
 * @property FxSource $fx_source
 * @property string $markup_percentage
 * @property string|null $rounding_profile_id
 * @property string|null $min_margin_percentage
 * @property bool $fx_clause_enabled
 * @property string|null $fx_clause_threshold_pct
 * @property string|null $fx_clause_template_key
 * @property CarbonInterface|null $valid_from
 * @property CarbonInterface|null $valid_to
 * @property bool $is_active
 * @property string|null $published_price_list_id
 * @property CarbonInterface|null $last_repriced_at
 */
final class CurrencyPriceList extends BaseEnterpriseModel
{
    protected $table = 'currency_price_lists';

    protected function casts(): array
    {
        return [
            'peg_source_type' => PegSourceType::class,
            'base_currency' => PricingCurrency::class,
            'target_currency' => PricingCurrency::class,
            'fx_source' => FxSource::class,
            'pegged_fx_rate' => 'decimal:6',
            'markup_percentage' => 'decimal:4',
            'min_margin_percentage' => 'decimal:4',
            'fx_clause_enabled' => 'boolean',
            'fx_clause_threshold_pct' => 'decimal:4',
            'valid_from' => 'date',
            'valid_to' => 'date',
            'is_active' => 'boolean',
            'last_repriced_at' => 'datetime',
        ];
    }

    /** @return BelongsTo<PriceList, $this> */
    public function basePriceList(): BelongsTo
    {
        return $this->belongsTo(PriceList::class, 'base_price_list_id');
    }

    /** @return BelongsTo<RoundingProfile, $this> */
    public function roundingProfile(): BelongsTo
    {
        return $this->belongsTo(RoundingProfile::class, 'rounding_profile_id');
    }

    /** @return HasMany<CurrencyPriceListItem, $this> */
    public function items(): HasMany
    {
        return $this->hasMany(CurrencyPriceListItem::class, 'currency_price_list_id');
    }

    /** @return HasOne<FxCorridorRule, $this> */
    public function corridorRule(): HasOne
    {
        return $this->hasOne(FxCorridorRule::class, 'currency_price_list_id');
    }

    /** @return HasMany<FxCorridorBreachProposal, $this> */
    public function proposals(): HasMany
    {
        return $this->hasMany(FxCorridorBreachProposal::class, 'currency_price_list_id');
    }
}
