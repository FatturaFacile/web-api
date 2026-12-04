<?php

declare(strict_types=1);

namespace Modules\AiGovernance\Domain\Exceptions;

/**
 * The user or a person referenced by the request objected to the AI processing (nLPD / GDPR right to object).
 */
final class AiOptOutException extends AiGovernanceException
{
    public function __construct(public readonly string $subjectType, public readonly string $subjectId)
    {
        parent::__construct('opted_out', 403, ['subject' => $subjectType]);
    }
}
