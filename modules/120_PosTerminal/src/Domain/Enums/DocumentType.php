<?php

declare(strict_types=1);

namespace Modules\PosTerminal\Domain\Enums;

use Modules\PosTerminal\Domain\Enums\Concerns\HasValues;

/**
 * Document produced at checkout: the plain receipt, or the immediate invoice the customer asks for at the counter.
 */
enum DocumentType: string
{
    use HasValues;

    case RECEIPT = 'receipt';
    case FATTURA_PA = 'fattura_pa';
    case SWISS_QR_BILL = 'swiss_qr_bill';
    case DOCUMENTO_COMMERCIALE = 'documento_commerciale';

    /** Documents that need a customer with fiscal data. */
    public function needsCustomer(): bool
    {
        return $this === self::FATTURA_PA || $this === self::SWISS_QR_BILL || $this === self::DOCUMENTO_COMMERCIALE;
    }

    /** Documents that become an invoice of the invoicing engine (the order then ends as `invoiced`). */
    public function isInvoice(): bool
    {
        return $this === self::FATTURA_PA || $this === self::SWISS_QR_BILL;
    }

    public function jurisdiction(): ?Jurisdiction
    {
        return match ($this) {
            self::FATTURA_PA, self::DOCUMENTO_COMMERCIALE => Jurisdiction::IT,
            self::SWISS_QR_BILL => Jurisdiction::CH,
            self::RECEIPT => null,
        };
    }
}
