<?php

declare(strict_types=1);

namespace Modules\MultiBranch\Concerns;

use Modules\MultiBranch\Application\Services\ActiveBranchContext;
use Modules\MultiBranch\Scopes\BranchScope;

/**
 * For the models of the commercial, accounting and warehouse documents that carry `branch_id`: the BranchScope narrows every query to the branches of the
 * request, and a new document without branch is filed under the branch the user works in.
 */
trait BelongsToBranch
{
    public static function bootBelongsToBranch(): void
    {
        static::addGlobalScope(new BranchScope);

        static::creating(static function ($model): void {
            if ($model->getAttribute('branch_id') === null) {
                $branchId = app(ActiveBranchContext::class)->defaultBranchId();

                if ($branchId !== null) {
                    $model->setAttribute('branch_id', $branchId);
                }
            }
        });
    }
}
