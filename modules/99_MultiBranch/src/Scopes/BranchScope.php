<?php

declare(strict_types=1);

namespace Modules\MultiBranch\Scopes;

use Illuminate\Database\Eloquent\Builder;
use Illuminate\Database\Eloquent\Model;
use Illuminate\Database\Eloquent\Scope;
use Modules\MultiBranch\Application\Services\ActiveBranchContext;

/**
 * Restricts the documents to the branches of the request (see ActiveBranchContext). Without a restriction (consolidated view, company that does not use the
 * branch scoping, console) the query is untouched. A document without branch is visible only without a restriction.
 */
final class BranchScope implements Scope
{
    public function apply(Builder $builder, Model $model): void
    {
        $ids = app(ActiveBranchContext::class)->branchIds();

        if ($ids === null) {
            return;
        }

        $column = $model->getTable().'.branch_id';

        if ($ids === []) {
            $builder->whereRaw('1 = 0');

            return;
        }

        $builder->whereIn($column, $ids);
    }
}
