<?php

declare(strict_types=1);

namespace Modules\NotaryVertical\Domain\Enums;

use Modules\NotaryVertical\Domain\Enums\Concerns\HasValues;

/**
 * Kind of movement of the dedicated account.
 */
enum LedgerMovementType: string
{
    use HasValues;

    case CLIENT_DEPOSIT = 'client_deposit';
    case MUI_DEBIT = 'mui_debit';
    case ESCROW_RELEASE = 'escrow_release';
    case INTEREST_ACCRUAL = 'interest_accrual';
    case INTEREST_REMITTANCE = 'interest_remittance';
    case FEE_TRANSFER = 'fee_transfer';
}
