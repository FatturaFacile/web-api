<?php

declare(strict_types=1);

namespace Modules\RmaEngine\Application\Contracts;

use Modules\RmaEngine\Application\Support\GatewayResult;
use Modules\RmaEngine\Models\RmaAuthorization;

/**
 * Treasury port (Mod 016): prepares the bank refund (ISO 20022 pain.001 credit transfer batch, camt reconciled later) of a credit note to the
 * IBAN of the customer. Returns null when no bank account of the company can pay in the currency, so the refund stays a manual payment.
 */
interface RefundPaymentGateway
{
    public function prepare(RmaAuthorization $rma, string $amount, string $beneficiaryName, string $iban, string $reference, ?string $userId): ?GatewayResult;
}
