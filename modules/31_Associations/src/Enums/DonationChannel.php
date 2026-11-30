<?php

declare(strict_types=1);

namespace Modules\Associations\Enums;

/**
 * How a donation reached the association; cash is not a traceable payment for the Italian deduction.
 */
enum DonationChannel: string
{
    case BankTransfer = 'bank_transfer';
    case QrBill = 'qr_bill';
    case Twint = 'twint';
    case Card = 'card';
    case SepaSdd = 'sepa_sdd';
    case Cash = 'cash';
}
