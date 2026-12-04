<?php

declare(strict_types=1);

namespace Modules\MultiEchelonInventory\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\HasMany;

/**
 * A purchasing consortium owned by the coordinating company: its members, the supplier price breaks of the agreement and the consolidated demand runs.
 *
 * @property string $code
 * @property string $name
 * @property string|null $supplier_id
 * @property string $currency
 * @property string $allocation_method
 * @property string $status
 * @property string|null $notes
 */
final class PurchasingConsortium extends BaseEnterpriseModel
{
    protected $table = 'purchasing_consortia';

    /**
     * @return HasMany<ConsortiumMember, $this>
     */
    public function members(): HasMany
    {
        return $this->hasMany(ConsortiumMember::class, 'consortium_id');
    }

    /**
     * @return HasMany<ConsortiumPriceBreak, $this>
     */
    public function priceBreaks(): HasMany
    {
        return $this->hasMany(ConsortiumPriceBreak::class, 'consortium_id');
    }

    /**
     * @return HasMany<ConsortiumRun, $this>
     */
    public function runs(): HasMany
    {
        return $this->hasMany(ConsortiumRun::class, 'consortium_id');
    }
}
