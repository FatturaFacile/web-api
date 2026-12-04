<?php

declare(strict_types=1);

namespace Modules\SDI\Events;

use Modules\SDI\Models\FpaDocument;

/**
 * An SDI receipt (RC, NS, MC, AT, DT, NE/EC, MT, SE) was applied to an electronic invoice envelope. Documents that are
 * not sales invoices (the Esterometro self-invoices) follow their own status from it.
 */
final readonly class SdiEnvelopeReceiptApplied
{
    public function __construct(
        public FpaDocument $document,
        public string $eventType,
        public ?string $message,
    ) {}
}
