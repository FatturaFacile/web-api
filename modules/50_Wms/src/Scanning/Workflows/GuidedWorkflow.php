<?php

declare(strict_types=1);

namespace Modules\Wms\Scanning\Workflows;

use Modules\Wms\Scanning\Gs1\DecodedScan;
use Modules\Wms\Scanning\Support\ScanOutcome;

/**
 * One guided warehouse flow. `verify` is read-only: it checks one scan of the flow and says what to scan next, never
 * throwing for a refused scan (the refusal is the feedback). `commit` posts the step and throws a ScanRuleViolation when the
 * rules refuse it, so an offline event can become a conflict.
 */
interface GuidedWorkflow
{
    /**
     * @param  array<string, mixed>  $payload
     * @param  array<string, mixed>  $resolution
     */
    public function verify(array $payload, DecodedScan $scan, array $resolution): ScanOutcome;

    /**
     * @param  array<string, mixed>  $payload
     */
    public function commit(array $payload, string $userId, string $deviceUid): ScanOutcome;
}
