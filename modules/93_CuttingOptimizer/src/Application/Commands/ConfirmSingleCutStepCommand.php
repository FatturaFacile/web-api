<?php

declare(strict_types=1);

namespace Modules\CuttingOptimizer\Application\Commands;

/**
 * Confirm one cut of the machine program and get the thermal labels of the pieces it releases.
 */
final readonly class ConfirmSingleCutStepCommand
{
    public function __construct(public string $jobId, public string $patternId, public int $stepNumber) {}
}
