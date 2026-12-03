<?php

declare(strict_types=1);

namespace Modules\IndustrialIot\Domain\Enums;

use Modules\IndustrialIot\Domain\Enums\Concerns\HasValues;

/**
 * State of a machine as normalised from the controller.
 */
enum MachineStatus: string
{
    use HasValues;

    case RUNNING_PRODUCTION = 'RUNNING_PRODUCTION';
    case SETUP = 'SETUP';
    case IDLE_STARVED = 'IDLE_STARVED';
    case UNPLANNED_BREAKDOWN = 'UNPLANNED_BREAKDOWN';
    case PLANNED_MAINTENANCE = 'PLANNED_MAINTENANCE';

    public function isRunning(): bool
    {
        return $this === self::RUNNING_PRODUCTION;
    }

    /** The category of the stop a non-running state opens (null while the machine produces). */
    public function stopCategory(): ?StopCategory
    {
        return match ($this) {
            self::RUNNING_PRODUCTION => null,
            self::SETUP => StopCategory::SETUP,
            self::IDLE_STARVED => StopCategory::IDLE_STARVED,
            self::UNPLANNED_BREAKDOWN => StopCategory::UNPLANNED_BREAKDOWN,
            self::PLANNED_MAINTENANCE => StopCategory::PLANNED_MAINTENANCE,
        };
    }

    /**
     * Controllers report states as free text or numeric codes: map the usual spellings onto the normalised state.
     */
    public static function fromController(string|int|bool|null $raw): self
    {
        if (is_bool($raw)) {
            return $raw ? self::RUNNING_PRODUCTION : self::IDLE_STARVED;
        }

        $key = strtoupper(trim((string) $raw));

        return self::tryFrom($key) ?? match ($key) {
            '1', 'RUN', 'RUNNING', 'EXECUTING', 'ACTIVE', 'AUTOMATIC', 'PRODUCTION' => self::RUNNING_PRODUCTION,
            '2', 'SETUP', 'SET_UP', 'CHANGEOVER' => self::SETUP,
            '3', 'FAULT', 'FAULTED', 'ALARM', 'ERROR', 'BREAKDOWN', 'E_STOP', 'ESTOP' => self::UNPLANNED_BREAKDOWN,
            '4', 'MAINTENANCE', 'SERVICE', 'PLANNED_STOP' => self::PLANNED_MAINTENANCE,
            default => self::IDLE_STARVED,
        };
    }
}
