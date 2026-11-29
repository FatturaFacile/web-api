<?php

declare(strict_types=1);

namespace Modules\PoolWellness\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Support\Carbon;
use Modules\PoolWellness\Domain\Enums\RegisterEntryType;

/**
 * Entry of the sanitary self-control register that is not a water test: filter backwash, fresh water make-up, balance tank sanitization, corrective
 * action or inspection. Water tests are the chemistry logs.
 *
 * @property string $installation_id
 * @property string|null $visit_id
 * @property RegisterEntryType $entry_type
 * @property Carbon $recorded_at
 * @property string|null $quantity_m3
 * @property string|null $corrective_action_code
 * @property string|null $notes
 * @property string|null $operator_id
 */
final class RegisterEntry extends BaseEnterpriseModel
{
    protected $table = 'pool_register_entries';

    protected function casts(): array
    {
        return [
            'entry_type' => RegisterEntryType::class,
            'recorded_at' => 'datetime',
            'quantity_m3' => 'decimal:2',
        ];
    }

    /**
     * @return BelongsTo<Installation, $this>
     */
    public function installation(): BelongsTo
    {
        return $this->belongsTo(Installation::class, 'installation_id');
    }
}
