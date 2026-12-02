<?php

declare(strict_types=1);

namespace Modules\PackagingCompliance\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\HasMany;
use Illuminate\Support\Carbon;

/**
 * Periodic declaration of the environmental contributions (CONAI Mod. 6.1 / 6.2 / 6.5 / 6.10, SWICO, SENS, INOBAT, VetroSwiss).
 *
 * @property string $country_iso
 * @property string $period_type
 * @property Carbon $period_start
 * @property Carbon $period_end
 * @property string $consortium_or_form_code
 * @property string $total_weight_kg
 * @property string $total_units
 * @property string $exempt_amount
 * @property string $total_amount
 * @property string $currency
 * @property string $status
 * @property Carbon|null $finalized_at
 * @property Carbon|null $exported_at
 */
final class EnvironmentalDeclaration extends BaseEnterpriseModel
{
    protected $table = 'environmental_declarations';

    protected function casts(): array
    {
        return [
            'period_start' => 'date',
            'period_end' => 'date',
            'total_weight_kg' => 'decimal:6',
            'total_units' => 'decimal:4',
            'exempt_amount' => 'decimal:4',
            'total_amount' => 'decimal:4',
            'finalized_at' => 'datetime',
            'exported_at' => 'datetime',
        ];
    }

    /** @return HasMany<EnvironmentalDeclarationLine, $this> */
    public function lines(): HasMany
    {
        return $this->hasMany(EnvironmentalDeclarationLine::class, 'declaration_id')->orderBy('tariff_code');
    }
}
