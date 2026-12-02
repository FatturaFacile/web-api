<?php

declare(strict_types=1);

namespace Modules\ScrapMetalTrading\Models;

use App\Models\Concerns\BelongsToTenant;
use Illuminate\Database\Eloquent\Concerns\HasUuids;
use Illuminate\Database\Eloquent\Model;
use Illuminate\Database\Eloquent\Relations\BelongsTo;

/**
 * @property string $metal_code
 * @property string $grade_code
 * @property string|null $cer_code
 * @property float $payable_kg
 * @property float $impurity_deduction_pct
 * @property float $yield_pct
 * @property float $unit_price_per_kg
 * @property float $line_total
 */
class WeighbridgeTicketItem extends Model
{
    use BelongsToTenant;
    use HasUuids;

    protected $table = 'weighbridge_ticket_items';

    protected $fillable = [
        'tenant_id',
        'weighbridge_ticket_id',
        'metal_code',
        'grade_code',
        'cer_code',
        'gross_item_kg',
        'impurity_deduction_pct',
        'yield_pct',
        'payable_kg',
        'pricing_source',
        'fixing_contract_id',
        'unit_price_per_kg',
        'line_total',
        'inspection_grade',
        'inspection_notes',
    ];

    protected $casts = [
        'gross_item_kg' => 'float',
        'impurity_deduction_pct' => 'float',
        'yield_pct' => 'float',
        'payable_kg' => 'float',
        'unit_price_per_kg' => 'float',
        'line_total' => 'float',
    ];

    public function ticket(): BelongsTo
    {
        return $this->belongsTo(WeighbridgeTicket::class, 'weighbridge_ticket_id');
    }
}
