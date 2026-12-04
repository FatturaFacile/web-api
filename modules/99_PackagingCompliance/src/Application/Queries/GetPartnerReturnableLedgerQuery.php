<?php

declare(strict_types=1);

namespace Modules\PackagingCompliance\Application\Queries;

/**
 * The returnable container statement of a partner: balances by container type and the ledger entries.
 */
final readonly class GetPartnerReturnableLedgerQuery
{
    public function __construct(public string $partnerId, public ?string $referenceDate = null) {}
}
