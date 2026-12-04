<?php

declare(strict_types=1);

namespace Modules\DebtAndLeasing\Models;

use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;

/**
 * The risconto attivo of the maxicanone booked for a fiscal year (idempotency record of the yearly deferral).
 *
 * @property string $leasing_contract_id
 * @property string|null $company_id
 * @property string|null $created_by
 * @property string|null $updated_by
 * @property int $fiscal_year
 * @property int $days
 * @property string $competence_amount
 * @property string $deferred_end_of_year
 * @property string $movement_amount
 * @property string|null $journal_entry_id
 * @property CarbonInterface|null $posted_at
 */
final class MaxicanonePosting extends BaseEnterpriseModel
{
    protected $table = 'leasing_maxicanone_postings';

    protected function casts(): array
    {
        return [
            'competence_amount' => 'decimal:4',
            'deferred_end_of_year' => 'decimal:4',
            'movement_amount' => 'decimal:4',
            'posted_at' => 'datetime',
        ];
    }
}
