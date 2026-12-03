<?php

declare(strict_types=1);

namespace Modules\RmaEngine\Application\Contracts;

use Modules\RmaEngine\Application\Support\FiscalAdvice;
use Modules\RmaEngine\Application\Support\GatewayResult;
use Modules\RmaEngine\Models\RmaAuthorization;

/**
 * Invoicing port (Mod 023/024/026): issues the credit note of a refund against the original invoice. Italy: electronic FatturaPA credit note
 * TD04 with DatiFattureCollegate; Switzerland: MWST compliant Gutschrift referencing the original invoice.
 */
interface CreditNoteGateway
{
    /**
     * @param  list<array{line_id: string, product_id: string, description: string, quantity: string, unit_price: string, tax_rate: string, natura: string|null}>  $items
     */
    public function issue(RmaAuthorization $rma, array $items, FiscalAdvice $advice, bool $issueNow, ?string $userId): GatewayResult;
}
