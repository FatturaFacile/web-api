<?php

declare(strict_types=1);

namespace Modules\RmaEngine\Application\Contracts;

use Modules\RmaEngine\Application\Support\GatewayResult;
use Modules\RmaEngine\Models\RmaAuthorization;

/**
 * Sales port (Mod 037): creates the zero-charge replacement sales order of a return and reserves its stock.
 */
interface ReplacementOrderGateway
{
    /**
     * @param  list<array{product_id: string, description: string, quantity: string, tax_rate: string}>  $lines
     */
    public function create(RmaAuthorization $rma, array $lines, ?string $userId): GatewayResult;
}
