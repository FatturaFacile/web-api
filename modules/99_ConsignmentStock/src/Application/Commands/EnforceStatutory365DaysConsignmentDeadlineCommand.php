<?php

declare(strict_types=1);

namespace Modules\ConsignmentStock\Application\Commands;

use DateTimeImmutable;

/**
 * Daily check of the open lot positions of the active company: alerts 30 and 7 days before the statutory deadline and, once it has passed, the invoice of the
 * taxable event (Art. 6 co. 2 lett. d DPR 633/1972, Art. 41-bis DL 331/1993) where the law or the agreement requires it.
 */
final readonly class EnforceStatutory365DaysConsignmentDeadlineCommand
{
    public function __construct(public ?DateTimeImmutable $today = null) {}
}
