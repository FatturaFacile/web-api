<?php

declare(strict_types=1);

namespace Modules\Contracts\Domain\Enums;

enum ClauseCategory: string
{
    case PaymentTerms = 'PaymentTerms';
    case AutoRenewal = 'AutoRenewal';
    case LiabilityCap = 'LiabilityCap';
    case Jurisdiction = 'Jurisdiction';
    case SLA = 'SLA';
    case Indexation = 'Indexation';
    case Confidentiality = 'Confidentiality';
    case Termination = 'Termination';
    case Other = 'Other';

    /**
     * @return list<string>
     */
    public static function values(): array
    {
        return array_map(static fn (self $case): string => $case->value, self::cases());
    }

    public function translationKey(): string
    {
        return 'CLM.CLAUSE_CATEGORY.'.$this->value;
    }
}
