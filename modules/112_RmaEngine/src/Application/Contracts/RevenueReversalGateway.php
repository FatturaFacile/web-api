<?php

declare(strict_types=1);

namespace Modules\RmaEngine\Application\Contracts;

use Modules\RmaEngine\Application\Support\GatewayResult;
use Modules\RmaEngine\Models\RmaAuthorization;

/**
 * Port of the proportional reversals that follow a refund: the sales agent commissions accrued on the original invoice (Mod 041) and the loyalty
 * points earned on the original sale (Mod 088). `$ratio` is the refunded share of the original gross amount (0 to 1, decimal string).
 */
interface RevenueReversalGateway
{
    public function reverseCommissions(RmaAuthorization $rma, string $ratio): ?GatewayResult;

    public function reverseLoyaltyPoints(RmaAuthorization $rma, string $ratio): ?GatewayResult;
}
