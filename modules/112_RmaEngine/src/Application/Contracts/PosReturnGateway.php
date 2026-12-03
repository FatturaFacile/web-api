<?php

declare(strict_types=1);

namespace Modules\RmaEngine\Application\Contracts;

use Modules\RmaEngine\Application\Support\GatewayResult;
use Modules\RmaEngine\Models\RmaAuthorization;

/**
 * Fiscal retail port (Mod 085/086): issues the Documento Commerciale di Reso that references the original RT receipt of a POS sale.
 */
interface PosReturnGateway
{
    /**
     * @param  list<array{pos_line_id: string, quantity: string}>  $lines
     */
    public function issue(RmaAuthorization $rma, array $lines): GatewayResult;
}
