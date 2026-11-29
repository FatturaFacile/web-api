<?php

declare(strict_types=1);

namespace Modules\NotaryVertical\Domain\Enums;

use Modules\NotaryVertical\Domain\Enums\Concerns\HasValues;

/**
 * Role of an appearing party (comparente) in the deed.
 */
enum PartyRole: string
{
    use HasValues;

    case BUYER = 'buyer';
    case SELLER = 'seller';
    case BORROWER = 'borrower';
    case BANK_REPRESENTATIVE = 'bank_representative';
    case SHAREHOLDER = 'shareholder';
    case TESTATOR = 'testator';
    case WITNESS = 'witness';
}
