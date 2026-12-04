<?php

declare(strict_types=1);

namespace Modules\SandboxProvisioning\Domain\Enums;

/**
 * Life cycle of a sandbox environment. Failed is the state of a provisioning that did not finish: the evaluator sees the error instead of waiting forever.
 */
enum EnvironmentStatus: string
{
    case Provisioning = 'provisioning';
    case Ready = 'ready';
    case ExpiredPurged = 'expired_purged';
    case Failed = 'failed';
}
