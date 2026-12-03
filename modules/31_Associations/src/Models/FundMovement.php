<?php

declare(strict_types=1);

namespace Modules\Associations\Models;

use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Modules\Associations\Enums\FundDirection;

/**
 * An allocation to or a release from a fund that is not a donation: an opening balance, a transfer, a cost charged to the fund.
 *
 * @property string $id
 * @property string $fund_project_id
 * @property FundDirection $direction
 * @property string $amount
 */
final class FundMovement extends AssociationRecord
{
    protected $table = 'assoc_fund_movements';

    protected function casts(): array
    {
        return ['direction' => FundDirection::class, 'amount' => 'decimal:2', 'moved_on' => 'date'];
    }

    public function fund(): BelongsTo
    {
        return $this->belongsTo(FundProject::class, 'fund_project_id');
    }
}
