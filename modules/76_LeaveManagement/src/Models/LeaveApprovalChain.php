<?php

declare(strict_types=1);

namespace Modules\LeaveManagement\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\HasMany;

/**
 * The approval chain of a leave type (optionally of one country): ordered steps, 1 to 3.
 *
 * @property string $name
 * @property string $leave_type
 * @property string|null $country
 * @property bool $is_active
 */
final class LeaveApprovalChain extends BaseEnterpriseModel
{
    protected $table = 'lm_leave_approval_chains';

    protected function casts(): array
    {
        return ['is_active' => 'boolean'];
    }

    /**
     * @return HasMany<LeaveApprovalChainStep, $this>
     */
    public function steps(): HasMany
    {
        return $this->hasMany(LeaveApprovalChainStep::class, 'chain_id')->orderBy('step_order');
    }
}
