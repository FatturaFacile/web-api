<?php

declare(strict_types=1);

namespace App\Domain\Procurement\Rfq\Contracts;

/**
 * Tells the portal users of an invited supplier, in-app, that a request for quotation is waiting for their bid.
 */
interface RfqInvitationPortalNotifierInterface
{
    /**
     * @return int number of portal users notified
     */
    public function notifyInvited(
        string $supplierId,
        string $rfqId,
        string $rfqNumber,
        string $rfqTitle,
        string $buyerCompanyName,
        string $submissionDeadlineIso,
    ): int;
}
