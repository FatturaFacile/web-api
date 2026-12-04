<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Database\Eloquent\Relations\HasMany;

/**
 * A pallet or box of a shipping notice, identified by its SSCC (unique in the company).
 *
 * @property string $id
 * @property string $tenant_id
 * @property string $asn_id
 * @property string $sscc
 * @property string $unit_type
 * @property string|null $gross_weight_kg
 */
final class AsnLogisticUnit extends BaseEnterpriseModel
{
    protected $table = 'sp_asn_logistic_units';

    protected function casts(): array
    {
        return ['gross_weight_kg' => 'decimal:3'];
    }

    /**
     * @return HasMany<AsnLogisticUnitLine, $this>
     */
    public function unitLines(): HasMany
    {
        return $this->hasMany(AsnLogisticUnitLine::class, 'logistic_unit_id');
    }

    /**
     * @return BelongsTo<Asn, $this>
     */
    public function asn(): BelongsTo
    {
        return $this->belongsTo(Asn::class, 'asn_id');
    }
}
