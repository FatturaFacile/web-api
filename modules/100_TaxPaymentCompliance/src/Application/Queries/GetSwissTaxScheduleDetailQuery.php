<?php

declare(strict_types=1);

namespace Modules\TaxPaymentCompliance\Application\Queries;

/** One Swiss schedule with the year-to-date profit comparison, the installments and the interest. */
final readonly class GetSwissTaxScheduleDetailQuery
{
    public function __construct(
        public string $id,
    ) {}
}
