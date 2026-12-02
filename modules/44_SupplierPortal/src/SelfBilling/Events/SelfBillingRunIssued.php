<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\SelfBilling\Events;

/**
 * A self-billed document was issued: transmitted to SDI (Italy) or published to the supplier (Switzerland). Listeners
 * (notifications, accounts payable) react to it; the document itself is already stored.
 */
final readonly class SelfBillingRunIssued
{
    public function __construct(
        public string $tenantId,
        public string $runId,
        public string $agreementId,
        public string $supplierId,
        public string $documentNumber,
        public string $fiscalRegime,
        public string $totalGross,
        public string $currency,
    ) {}
}
