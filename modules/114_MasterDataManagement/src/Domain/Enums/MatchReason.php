<?php

declare(strict_types=1);

namespace Modules\MasterDataManagement\Domain\Enums;

enum MatchReason: string
{
    case ExactVatMatch = 'ExactVatMatch';
    case ExactTaxCodeMatch = 'ExactTaxCodeMatch';
    case FuzzyNameTrigram = 'FuzzyNameTrigram';
    case PhoneticMatch = 'PhoneticMatch';
    case SameIban = 'SameIban';
    case SamePhoneOrDomain = 'SamePhoneOrDomain';
}
