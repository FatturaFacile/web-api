<?php

declare(strict_types=1);

namespace Modules\Associations\Enums;

/**
 * Payment channel of an annual membership fee.
 */
enum FeeChannel: string
{
    case SwissQrBill = 'swiss_qr_bill';
    case SepaSdd = 'sepa_sdd';
    case FatturaPa = 'fattura_pa';
    case Stripe = 'stripe';
    case Manual = 'manual';
}
