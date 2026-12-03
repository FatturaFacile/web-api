<?php

declare(strict_types=1);

namespace Modules\GroupConsolidation\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;

/**
 * Debit / credit line of a consolidation journal, with the rate, formula and source of the figure.
 */
final class ConsEliminationJournalLine extends BaseEnterpriseModel
{
    protected $table = 'cons_elimination_journal_lines';

    /**
     * @return array<string, mixed>
     */
    protected function casts(): array
    {
        return [
            'line_no' => 'integer',
            'debit' => 'decimal:4',
            'credit' => 'decimal:4',
            'fx_rate' => 'decimal:8',
            'is_variance' => 'boolean',
        ];
    }


    /** @return BelongsTo<ConsEliminationJournal, $this> */
    public function journal(): BelongsTo
    {
        return $this->belongsTo(ConsEliminationJournal::class, 'journal_id');
    }
}
