<?php

declare(strict_types=1);

namespace Modules\GrantsInnovation\Models;

use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;

/**
 * Innolink milestone of a project with its cash and in-kind budget.
 *
 * @property string $project_id
 * @property string $code
 * @property string $title
 * @property CarbonInterface|null $due_date
 * @property string $cash_budget
 * @property string $in_kind_budget
 * @property string $status
 */
final class Milestone extends BaseEnterpriseModel
{
    protected $table = 'grants_milestones';

    protected function casts(): array
    {
        return [
            'due_date' => 'date',
            'cash_budget' => 'decimal:2',
            'in_kind_budget' => 'decimal:2',
        ];
    }

    /** @return BelongsTo<InnovationProject, $this> */
    public function project(): BelongsTo
    {
        return $this->belongsTo(InnovationProject::class, 'project_id');
    }
}
