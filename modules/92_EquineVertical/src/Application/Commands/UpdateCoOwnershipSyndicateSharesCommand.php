<?php

declare(strict_types=1);

namespace Modules\EquineVertical\Application\Commands;

/**
 * Replace the syndicate shares of a horse; the active shares must total 100.0000 %.
 */
final readonly class UpdateCoOwnershipSyndicateSharesCommand
{
    /**
     * @param  list<array{owner_customer_id: string, ownership_percentage: string|int|float, is_syndicate_manager?: bool, valid_from?: string|null, valid_to?: string|null}>  $shares
     */
    public function __construct(
        public string $dossierId,
        public array $shares,
    ) {}
}
