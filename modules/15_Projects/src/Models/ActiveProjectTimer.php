<?php

declare(strict_types=1);

namespace Modules\Projects\Models;

use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;

/**
 * The running (or paused) timer of an employee (Mod 080). There is at most one per employee: starting another one stops
 * and logs the running one first, so no time is lost.
 *
 * @property string $id
 * @property string $tenant_id
 * @property string|null $company_id
 * @property string $employee_id
 * @property string $project_id
 * @property string|null $wbs_node_id
 * @property string|null $ticket_id
 * @property string $activity_type_code
 * @property bool $is_billable
 * @property string|null $description
 * @property CarbonInterface $started_at Start of the current running stretch (reset on resume).
 * @property int $accumulated_seconds Seconds of the stretches already closed by pauses.
 * @property bool $is_paused
 */
final class ActiveProjectTimer extends BaseEnterpriseModel
{
    protected $table = 'project_active_timers';

    protected function casts(): array
    {
        return [
            'is_billable' => 'boolean',
            'is_paused' => 'boolean',
            'accumulated_seconds' => 'integer',
            'started_at' => 'datetime',
        ];
    }

    /**
     * Seconds counted so far: the closed stretches plus the one running now.
     */
    public function elapsedSeconds(?CarbonInterface $now = null): int
    {
        $now ??= now();

        if ($this->is_paused) {
            return $this->accumulated_seconds;
        }

        return $this->accumulated_seconds + max(0, (int) $this->started_at->diffInSeconds($now, true));
    }

    /**
     * @return BelongsTo<Project, $this>
     */
    public function project(): BelongsTo
    {
        return $this->belongsTo(Project::class, 'project_id');
    }

    /**
     * @return BelongsTo<ProjectWbsNode, $this>
     */
    public function wbsNode(): BelongsTo
    {
        return $this->belongsTo(ProjectWbsNode::class, 'wbs_node_id');
    }
}
