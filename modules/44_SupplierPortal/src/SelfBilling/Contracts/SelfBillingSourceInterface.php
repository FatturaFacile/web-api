<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\SelfBilling\Contracts;

use Carbon\CarbonImmutable;
use Modules\SupplierPortal\SelfBilling\Enums\SourceType;
use Modules\SupplierPortal\SelfBilling\Models\SelfBillingAgreement;
use Modules\SupplierPortal\SelfBilling\Support\SourceItem;

/**
 * Where the billable records of an agreement come from. An implementation lists what is approved, belongs to the
 * supplier of the agreement, falls in the period and has not been claimed by a billing run yet.
 */
interface SelfBillingSourceInterface
{
    public function type(): SourceType;

    /**
     * The unbilled records of the agreement between two dates (inclusive), oldest first.
     *
     * @return list<SourceItem>
     */
    public function unbilled(SelfBillingAgreement $agreement, CarbonImmutable $from, CarbonImmutable $to): array;

    /**
     * The records with the given ids, when they are still unbilled and belong to the agreement. Used to bill a chosen
     * subset on demand.
     *
     * @param  list<string>  $sourceIds
     * @return list<SourceItem>
     */
    public function unbilledByIds(SelfBillingAgreement $agreement, array $sourceIds): array;
}
