<?php

declare(strict_types=1);

namespace Modules\SupplierMaster\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Support\Carbon;

/**
 * An audited authorisation to keep buying from a supplier that fails the compliance gate, with the reason, the stages
 * it covers and an optional end date.
 *
 * @property string $supplier_id
 * @property list<string> $actions
 * @property string $reason
 * @property string $granted_by
 * @property Carbon|null $valid_until
 * @property Carbon|null $revoked_at
 */
final class PoOverride extends BaseEnterpriseModel
{
    protected $table = 'supplier_po_overrides';

    protected function casts(): array
    {
        return ['actions' => 'array', 'valid_until' => 'date', 'revoked_at' => 'datetime'];
    }

    public function isActive(string $stage, ?string $onDate = null): bool
    {
        $day = $onDate ?? now()->toDateString();

        return $this->revoked_at === null
            && in_array($stage, (array) $this->actions, true)
            && ($this->valid_until === null || $this->valid_until->toDateString() >= $day);
    }
}
