<?php

declare(strict_types=1);

namespace Modules\FiscalPrinters\Domain\Contracts;

use Modules\FiscalPrinters\Domain\Exceptions\FiscalComplianceException;
use Modules\FiscalPrinters\Domain\Services\ComplianceStrategyResolver;
use Modules\FiscalPrinters\Domain\ValueObjects\PreparedReceipt;
use Modules\FiscalPrinters\Domain\ValueObjects\ReceiptDraft;
use Modules\FiscalPrinters\Models\FiscalPrinterDevice;

/**
 * The fiscal rules of one country applied to a receipt: validation, VAT split, tender split and rounding. The strategy of a device is chosen by its
 * country code (IT or CH), see {@see ComplianceStrategyResolver}.
 */
interface PosFiscalComplianceStrategy
{
    public function countryCode(): string;

    /**
     * @throws FiscalComplianceException when the receipt breaks a rule of the country
     */
    public function prepare(ReceiptDraft $draft, FiscalPrinterDevice $device): PreparedReceipt;
}
