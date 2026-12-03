<?php

declare(strict_types=1);

namespace Modules\IndustrialIot\Domain\Services;

use Modules\IndustrialIot\Domain\Enums\MachineStatus;
use Modules\IndustrialIot\Domain\Enums\StopCategory;

/**
 * Stop detection of the state machine: what a transition between two machine states does to the stop events, and how long stops are classified.
 */
final class StopClassifier
{
    public const string OPEN = 'open';

    public const string CLOSE = 'close';

    public const string CLOSE_AND_OPEN = 'close_and_open';

    public const string NONE = 'none';

    /**
     * @return string one of OPEN (production -> stop), CLOSE (stop -> production), CLOSE_AND_OPEN (stop -> another kind of stop) or NONE
     */
    public static function transition(?MachineStatus $previous, MachineStatus $next): string
    {
        $wasStopped = $previous !== null && ! $previous->isRunning();
        $isStopped = ! $next->isRunning();

        return match (true) {
            ! $wasStopped && $isStopped => self::OPEN,
            $wasStopped && ! $isStopped => self::CLOSE,
            $wasStopped && $isStopped && $previous !== $next => self::CLOSE_AND_OPEN,
            default => self::NONE,
        };
    }

    /** A stop shorter than the threshold is a micro-stop. */
    public static function isMicroStop(int $durationSeconds, int $thresholdSeconds): bool
    {
        return $durationSeconds < $thresholdSeconds;
    }

    /** An open stop that went past the threshold and belongs to a category the operator has to explain. */
    public static function requiresReason(StopCategory $category, int $durationSeconds, int $thresholdSeconds, ?string $reasonAlreadyGiven): bool
    {
        return $reasonAlreadyGiven === null && $category->needsOperatorReason() && $durationSeconds >= $thresholdSeconds;
    }
}
