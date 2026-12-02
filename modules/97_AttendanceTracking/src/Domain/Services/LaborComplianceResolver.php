<?php

declare(strict_types=1);

namespace Modules\AttendanceTracking\Domain\Services;

use InvalidArgumentException;
use Modules\AttendanceTracking\Domain\Contracts\LaborComplianceEvaluator;
use Modules\AttendanceTracking\Domain\Enums\Jurisdiction;

/**
 * The evaluator of a jurisdiction. A collective agreement (CCNL, CCL) plugs in a stricter evaluator by tagging it with
 * 'attendance_tracking.evaluators' after the provider of the module; the last evaluator of a jurisdiction wins.
 */
final class LaborComplianceResolver
{
    /** @var array<string, LaborComplianceEvaluator> */
    private array $evaluators = [];

    /**
     * @param  iterable<LaborComplianceEvaluator>  $evaluators
     */
    public function __construct(iterable $evaluators)
    {
        foreach ($evaluators as $evaluator) {
            $this->evaluators[$evaluator->jurisdiction()->value] = $evaluator;
        }
    }

    public function for(Jurisdiction $jurisdiction): LaborComplianceEvaluator
    {
        return $this->evaluators[$jurisdiction->value] ?? throw new InvalidArgumentException("No labour compliance evaluator for {$jurisdiction->value}.");
    }
}
