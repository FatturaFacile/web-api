<?php

declare(strict_types=1);

namespace Modules\SupplierMaster\Domain\Enums;

/**
 * A strategic / preferred, B approved, C conditional (watch list), D blocked / critical.
 */
enum RatingTier: string
{
    case A = 'A';
    case B = 'B';
    case C = 'C';
    case D = 'D';

    public static function fromScore(float $score, int $aFrom, int $bFrom, int $cFrom): self
    {
        return match (true) {
            $score >= $aFrom => self::A,
            $score >= $bFrom => self::B,
            $score >= $cFrom => self::C,
            default => self::D,
        };
    }
}
