<?php

declare(strict_types=1);

namespace Modules\ConversationalPortalAiBot\Domain\Enums;

/**
 * Result of a tool call recorded in the audit.
 */
enum ToolOutcome: string
{
    case Allowed = 'allowed';
    case DeniedUnauthorized = 'denied_unauthorized';
    case DeniedInjection = 'denied_injection';
    case Executed = 'executed';
    case Failed = 'failed';
}
