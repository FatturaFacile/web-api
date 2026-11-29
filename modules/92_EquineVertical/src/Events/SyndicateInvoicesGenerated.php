<?php

declare(strict_types=1);

namespace Modules\EquineVertical\Events;

/**
 * The syndicate split billing of a horse produced one invoice per co-owner.
 */
final readonly class SyndicateInvoicesGenerated
{
    /**
     * @param  list<string>  $invoiceIds
     */
    public function __construct(
        public string $batchId,
        public string $dossierId,
        public array $invoiceIds,
    ) {}
}
