<?php

declare(strict_types=1);

namespace Modules\AiGovernance\Domain\Exceptions;

/**
 * The transparency register is append only: a record cannot be changed or removed.
 */
final class ImmutableAuditLogException extends AiGovernanceException
{
    public function __construct()
    {
        parent::__construct('audit_immutable', 409);
    }
}
