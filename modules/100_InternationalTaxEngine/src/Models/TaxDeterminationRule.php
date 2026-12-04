<?php

declare(strict_types=1);

namespace Modules\InternationalTaxEngine\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Enterprise\MultiTenant\Concerns\AllowsGlobalRecords;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Database\Eloquent\Relations\HasMany;
use Modules\InternationalTaxEngine\Domain\Enums\RateResolution;

/**
 * A rule of the cross-border decision matrix, evaluated in ascending priority order.
 *
 * @property string $rule_key
 * @property int $priority_order
 * @property string $seller_fiscal_country
 * @property string $ship_from_country
 * @property string $ship_to_country
 * @property string|null $buyer_type
 * @property string|null $product_tax_group
 * @property bool|null $requires_oss_threshold_exceeded
 * @property bool|null $requires_ch_mail_order_threshold_exceeded
 * @property bool|null $requires_valid_vies
 * @property string|null $max_consignment_value_eur
 * @property string|null $resolved_vat_code_id
 * @property RateResolution $rate_resolution
 * @property string|null $regime
 * @property list<string>|null $handling_flags
 * @property bool $is_active
 */
final class TaxDeterminationRule extends BaseEnterpriseModel
{
    use AllowsGlobalRecords;

    protected $table = 'tax_engine_determination_rules';

    protected function casts(): array
    {
        return [
            'priority_order' => 'integer',
            'requires_oss_threshold_exceeded' => 'boolean',
            'requires_ch_mail_order_threshold_exceeded' => 'boolean',
            'requires_valid_vies' => 'boolean',
            'max_consignment_value_eur' => 'decimal:2',
            'rate_resolution' => RateResolution::class,
            'handling_flags' => 'array',
            'is_active' => 'boolean',
        ];
    }

    /**
     * @return BelongsTo<VatCode, $this>
     */
    public function resolvedVatCode(): BelongsTo
    {
        return $this->belongsTo(VatCode::class, 'resolved_vat_code_id');
    }

    /**
     * @return HasMany<TaxDeterminationRuleTranslation, $this>
     */
    public function translations(): HasMany
    {
        return $this->hasMany(TaxDeterminationRuleTranslation::class, 'rule_id');
    }
}
