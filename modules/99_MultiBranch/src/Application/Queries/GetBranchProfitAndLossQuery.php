<?php

declare(strict_types=1);

namespace Modules\MultiBranch\Application\Queries;

/**
 * Profit and loss by branch / local unit over a period, with the consolidated total.
 */
final readonly class GetBranchProfitAndLossQuery
{
    /**
     * @param  list<string>|null  $branchIds  Branches to compare; null for every branch the user may see.
     */
    public function __construct(
        public string $from,
        public string $to,
        public ?array $branchIds = null,
    ) {}
}
