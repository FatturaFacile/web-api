<?php

declare(strict_types=1);

namespace Modules\AiGovernance\Domain\Exceptions;

/**
 * A business rule of the configuration or of a review is not met (unsafe fallback, review not pending, unknown subject, ...).
 */
final class AiGovernanceRuleException extends AiGovernanceException
{
    /**
     * @param  array<string, scalar|null>  $context
     */
    public static function because(string $errorKey, int $status = 422, array $context = []): self
    {
        return new self($errorKey, $status, $context);
    }
}
