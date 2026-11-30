<?php

declare(strict_types=1);

namespace Modules\Associations\Models;

use Illuminate\Database\Eloquent\Relations\HasMany;
use Modules\Associations\Enums\FundType;

/**
 * A fund of the association with its own purpose (fondo vincolato / zweckgebundener Fonds). Donations without a fund belong to the unrestricted fund.
 *
 * @property string $id
 * @property string $code
 * @property string $name
 * @property FundType $fund_type
 * @property ?string $target_amount
 */
final class FundProject extends AssociationRecord
{
    protected $table = 'assoc_fund_projects';

    protected function casts(): array
    {
        return ['fund_type' => FundType::class, 'target_amount' => 'decimal:2', 'starts_on' => 'date', 'ends_on' => 'date', 'is_active' => 'boolean'];
    }

    public function movements(): HasMany
    {
        return $this->hasMany(FundMovement::class, 'fund_project_id');
    }

    public function donations(): HasMany
    {
        return $this->hasMany(Donation::class, 'fund_project_id');
    }
}
