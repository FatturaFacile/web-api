<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;

/**
 * The quantity of a shipping notice line packed in a logistic unit.
 *
 * @property string $id
 * @property string $tenant_id
 * @property string $logistic_unit_id
 * @property string $asn_line_id
 * @property string $quantity
 */
final class AsnLogisticUnitLine extends BaseEnterpriseModel
{
    protected $table = 'sp_asn_logistic_unit_lines';

    protected function casts(): array
    {
        return ['quantity' => 'decimal:4'];
    }

    /**
     * @return BelongsTo<AsnLine, $this>
     */
    public function asnLine(): BelongsTo
    {
        return $this->belongsTo(AsnLine::class, 'asn_line_id');
    }
}
