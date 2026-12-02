<?php

declare(strict_types=1);

namespace Modules\PagoPaEbillHub\Application\Queries;

/**
 * Asks the SIX Paynet recipient directory whether a customer takes eBills of a biller. The identifier is looked up in the order eBill account id, Swiss UID,
 * e-mail; what the query does not carry is taken from the customer record.
 */
final readonly class VerifyEbillRecipientSubscriptionQuery
{
    public function __construct(
        public string $billerProfileId,
        public ?string $customerId = null,
        public ?string $email = null,
        public ?string $uid = null,
        public ?string $ebillAccountId = null,
        public bool $forceRefresh = false,
    ) {}
}
