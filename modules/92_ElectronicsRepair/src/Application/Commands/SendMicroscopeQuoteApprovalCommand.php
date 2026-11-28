<?php

declare(strict_types=1);

namespace Modules\ElectronicsRepair\Application\Commands;

use Illuminate\Http\UploadedFile;

/**
 * Attaches a microscope photo and the extra repair cost to a ticket and sends the 1-click approval link to the customer.
 */
final readonly class SendMicroscopeQuoteApprovalCommand
{
    public function __construct(
        public string $ticketId,
        public UploadedFile $photo,
        public ?string $finding,
        public float $quoteDelta,
        public ?string $channel,
        public ?string $actorId,
    ) {}
}
