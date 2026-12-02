<?php

declare(strict_types=1);

namespace Modules\MultiBranch\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;

/**
 * The branches a user works in. A row without branch and with `can_view_all_branches` grants the consolidated view of every branch (management, accounting).
 *
 * @property string $user_id
 * @property string|null $branch_id
 * @property bool $is_default_branch
 * @property bool $can_view_all_branches
 */
final class UserBranchAssignment extends BaseEnterpriseModel
{
    protected $table = 'user_branch_assignments';

    protected function casts(): array
    {
        return [
            'is_default_branch' => 'boolean',
            'can_view_all_branches' => 'boolean',
        ];
    }

    /**
     * @return BelongsTo<CompanyBranchLocation, $this>
     */
    public function branch(): BelongsTo
    {
        return $this->belongsTo(CompanyBranchLocation::class, 'branch_id');
    }
}
