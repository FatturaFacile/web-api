<?php

declare(strict_types=1);

namespace Modules\SupplierMaster\Domain\Enums;

enum OnboardingStatus: string
{
    case Draft = 'draft';
    case InProgress = 'in_progress';
    case Submitted = 'submitted';
    case Approved = 'approved';
    case Rejected = 'rejected';

    public function isEditable(): bool
    {
        return in_array($this, [self::Draft, self::InProgress, self::Rejected], true);
    }
}
