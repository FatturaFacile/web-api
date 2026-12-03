<?php

declare(strict_types=1);

namespace Modules\ConversationalPortalAiBot\Domain\Enums;

/**
 * Priority of a handoff; decides the SLA target.
 */
enum HandoffPriority: string
{
    case Urgent = 'urgent';
    case High = 'high';
    case Normal = 'normal';
    case Low = 'low';
}
