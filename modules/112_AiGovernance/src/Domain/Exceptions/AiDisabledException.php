<?php

declare(strict_types=1);

namespace Modules\AiGovernance\Domain\Exceptions;

/**
 * The company switched the AI processing off.
 */
final class AiDisabledException extends AiGovernanceException
{
    public function __construct()
    {
        parent::__construct('ai_disabled', 403);
    }
}
