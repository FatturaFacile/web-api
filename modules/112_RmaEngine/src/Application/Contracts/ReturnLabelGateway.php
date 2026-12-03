<?php

declare(strict_types=1);

namespace Modules\RmaEngine\Application\Contracts;

use Modules\RmaEngine\Application\Support\ReturnLabel;
use Modules\RmaEngine\Models\RmaAuthorization;

/**
 * Shipping engine port (Mod 057): books a prepaid return waybill with a carrier and renders the printable label with the scannable RMA barcode.
 */
interface ReturnLabelGateway
{
    /**
     * @return array<string, string> carrier code => display name
     */
    public function carriers(): array;

    public function generate(RmaAuthorization $rma, string $carrierCode): ReturnLabel;

    /**
     * The printable label (HTML markup with the barcodes) of a return that already has a waybill.
     */
    public function render(RmaAuthorization $rma): string;
}
