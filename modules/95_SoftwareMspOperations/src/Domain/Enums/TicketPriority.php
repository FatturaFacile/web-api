<?php

declare(strict_types=1);

namespace Modules\SoftwareMspOperations\Domain\Enums;

use Modules\SoftwareMspOperations\Domain\Enums\Concerns\HasValues;

/**
 * Urgency class P1 (critical) to P4 (low) of an MSP ticket. The helpdesk stores low / medium / high / critical (and the legacy normal / urgent):
 * they map onto the four classes the SLA matrices and the hour multipliers are defined on.
 */
enum TicketPriority: string
{
    use HasValues;

    case P1 = 'P1';
    case P2 = 'P2';
    case P3 = 'P3';
    case P4 = 'P4';

    public static function fromTicket(?string $priority): self
    {
        return match (strtolower(trim((string) $priority))) {
            'critical', 'urgent', 'p1' => self::P1,
            'high', 'p2' => self::P2,
            'medium', 'normal', 'p3' => self::P3,
            default => self::P4,
        };
    }
}
