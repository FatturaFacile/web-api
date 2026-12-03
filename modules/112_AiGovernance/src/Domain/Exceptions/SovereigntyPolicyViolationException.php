<?php

declare(strict_types=1);

namespace Modules\AiGovernance\Domain\Exceptions;

use Modules\AiGovernance\Domain\Enums\DataSensitivityClass;

/**
 * No route satisfies the sovereignty rules of the data class: the gateway fails closed instead of falling back to a cloud provider.
 */
final class SovereigntyPolicyViolationException extends AiGovernanceException
{
    public function __construct(public readonly DataSensitivityClass $class, string $errorKey = 'no_sovereign_route')
    {
        parent::__construct($errorKey, 403, ['class' => $class->value]);
    }
}
