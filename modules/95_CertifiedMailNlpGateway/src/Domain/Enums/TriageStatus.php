<?php

declare(strict_types=1);

namespace Modules\CertifiedMailNlpGateway\Domain\Enums;

enum TriageStatus: string
{
    case Unassigned = 'unassigned';
    case Assigned = 'assigned';
    case InProgress = 'in_progress';
    case Replied = 'replied';
    case Archived = 'archived';
    case FalsePositive = 'false_positive';

    public function isOpen(): bool
    {
        return in_array($this, [self::Unassigned, self::Assigned, self::InProgress], true);
    }
}
