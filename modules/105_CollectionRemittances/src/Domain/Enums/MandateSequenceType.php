<?php

declare(strict_types=1);

namespace Modules\CollectionRemittances\Domain\Enums;

use Modules\CollectionRemittances\Domain\Enums\Concerns\HasValues;

/**
 * SEPA sequence type of a mandate (FRST then RCUR; OOFF and FNAL close the mandate).
 */
enum MandateSequenceType: string
{
    use HasValues;

    case FRST = 'FRST';
    case RCUR = 'RCUR';
    case OOFF = 'OOFF';
    case FNAL = 'FNAL';

    /** The sequence type after a successful collection. */
    public function afterCollection(): self
    {
        return match ($this) {
            self::FRST => self::RCUR,
            default => $this,
        };
    }

    public function closesMandate(): bool
    {
        return $this === self::OOFF || $this === self::FNAL;
    }
}
