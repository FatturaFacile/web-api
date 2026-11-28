<?php

declare(strict_types=1);

namespace Modules\SolarOm\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Support\Carbon;

/**
 * Link between an O&M billing source and the invoice or credit note generated for it.
 *
 * @property Carbon|null $period_from
 * @property Carbon|null $period_to
 */
final class OmInvoice extends BaseEnterpriseModel
{
    protected $table = 'solar_om_invoices';

    protected function casts(): array
    {
        return [
            'period_from' => 'date',
            'period_to' => 'date',
            'amount' => 'float',
        ];
    }

    /**
     * @return BelongsTo<PlantTwin, $this>
     */
    public function plant(): BelongsTo
    {
        return $this->belongsTo(PlantTwin::class, 'plant_id');
    }
}
