<?php

declare(strict_types=1);

namespace Modules\MultiCountryTaxEngine\Models;

use Carbon\CarbonInterface;
use Enterprise\MultiTenant\Concerns\AllowsGlobalRecords;
use Enterprise\MultiTenant\Concerns\BelongsToTenant;
use Illuminate\Database\Eloquent\Builder;
use Illuminate\Database\Eloquent\Concerns\HasUuids;
use Illuminate\Database\Eloquent\Model;
use Illuminate\Database\Eloquent\SoftDeletes;

final class TaxRuleMatrix extends Model
{
    use AllowsGlobalRecords;
    use BelongsToTenant;
    use HasUuids;
    use SoftDeletes;

    protected $table = 'tax_rule_matrices';

    protected $fillable = [
        'tenant_id',
        'rule_code',
        'seller_country',
        'buyer_country',
        'buyer_country_group',
        'buyer_type',
        'vat_validation_status',
        'product_category',
        'regime',
        'rate_type',
        'uncl5305_category_code',
        'natura_iva_code',
        'vatex_code',
        'exemption_reason_key',
        'legal_notice_key',
        'threshold_amount',
        'threshold_currency',
        'priority',
        'valid_from',
        'valid_to',
        'is_active',
    ];

    protected function casts(): array
    {
        return [
            'threshold_amount' => 'decimal:2',
            'priority' => 'integer',
            'valid_from' => 'date',
            'valid_to' => 'date',
            'is_active' => 'boolean',
        ];
    }

    public function scopeEffectiveOn(Builder $query, CarbonInterface|string $supplyDate): Builder
    {
        $dateStr = $supplyDate instanceof CarbonInterface ? $supplyDate->toDateString() : $supplyDate;

        return $query
            ->where('is_active', true)
            ->whereDate('valid_from', '<=', $dateStr)
            ->where(function (Builder $q) use ($dateStr): void {
                $q->whereNull('valid_to')
                    ->orWhereDate('valid_to', '>=', $dateStr);
            });
    }
}
