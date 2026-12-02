<?php

declare(strict_types=1);

namespace Modules\MultiCountryTaxEngine\Models;

use Carbon\CarbonInterface;
use Enterprise\MultiTenant\Concerns\AllowsGlobalRecords;
use Enterprise\MultiTenant\Concerns\BelongsToTenant;
use Illuminate\Database\Eloquent\Builder;
use Illuminate\Database\Eloquent\Concerns\HasUuids;
use Illuminate\Database\Eloquent\Model;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Database\Eloquent\SoftDeletes;

final class TaxRateVersion extends Model
{
    use AllowsGlobalRecords;
    use BelongsToTenant;
    use HasUuids;
    use SoftDeletes;

    protected $table = 'tax_rate_versions';

    protected $fillable = [
        'tenant_id',
        'jurisdiction_id',
        'rate_type',
        'rate_percentage',
        'uncl5305_category_code',
        'natura_iva_code',
        'vatex_code',
        'valid_from',
        'valid_to',
        'description_key',
        'legal_reference',
        'is_active',
    ];

    protected function casts(): array
    {
        return [
            'rate_percentage' => 'decimal:3',
            'valid_from' => 'date',
            'valid_to' => 'date',
            'is_active' => 'boolean',
        ];
    }

    public function jurisdiction(): BelongsTo
    {
        return $this->belongsTo(TaxJurisdiction::class, 'jurisdiction_id');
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
