<?php

declare(strict_types=1);

namespace Modules\ScrapMetalTrading\Models;

use App\Models\Concerns\BelongsToTenant;
use Illuminate\Database\Eloquent\Concerns\HasUuids;
use Illuminate\Database\Eloquent\Model;

class LmeFixingContract extends Model
{
    use BelongsToTenant;
    use HasUuids;

    protected $table = 'metal_fixing_contracts';

    protected $fillable = [
        'tenant_id',
        'contract_number',
        'supplier_id',
        'supplier_name',
        'metal_code',
        'locked_tonnage',
        'consumed_tonnage',
        'fixed_price_per_ton',
        'currency',
        'valid_from',
        'valid_until',
        'status',
    ];

    protected $casts = [
        'locked_tonnage' => 'float',
        'consumed_tonnage' => 'float',
        'fixed_price_per_ton' => 'float',
        'valid_from' => 'date:Y-m-d',
        'valid_until' => 'date:Y-m-d',
    ];

    public function getRemainingTonnageAttribute(): float
    {
        return round(max(0.0, $this->locked_tonnage - $this->consumed_tonnage), 4);
    }

    public function consumeTonnage(float $tonnage): void
    {
        $this->consumed_tonnage = round($this->consumed_tonnage + $tonnage, 4);
        if ($this->consumed_tonnage >= $this->locked_tonnage) {
            $this->status = 'EXHAUSTED';
        }
        $this->save();
    }
}
