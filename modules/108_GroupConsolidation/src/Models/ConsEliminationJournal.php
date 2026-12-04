<?php

declare(strict_types=1);

namespace Modules\GroupConsolidation\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\HasMany;
use Modules\GroupConsolidation\Domain\Enums\EliminationPhase;

/**
 * Numbered consolidation journal: automatic elimination of a phase or manual GAAP adjustment.
 */
final class ConsEliminationJournal extends BaseEnterpriseModel
{
    protected $table = 'cons_elimination_journals';

    /**
     * @return array<string, mixed>
     */
    protected function casts(): array
    {
        return [
            'phase' => EliminationPhase::class,
            'is_automatic' => 'boolean',
            'description_params' => 'array',
        ];
    }


    /** @return HasMany<ConsEliminationJournalLine, $this> */
    public function lines(): HasMany
    {
        return $this->hasMany(ConsEliminationJournalLine::class, 'journal_id')->orderBy('line_no');
    }
}
