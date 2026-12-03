<?php

declare(strict_types=1);

namespace Modules\RmaEngine\Application\Commands;

use Modules\RmaEngine\Domain\Enums\ReturnChannel;

/**
 * Open a return request against an original invoice, sales order or POS receipt, from the customer portal, e-commerce, POS or the B2B back office.
 *
 * @phpstan-type RequestedLine array{source_line_id: string, requested_qty: string|int|float, return_reason_code: string, lot_number?: string|null, serial_number?: string|null, photo_attachments?: list<array<string, mixed>>|null}
 */
final readonly class CreateRmaRequestCommand
{
    /**
     * @param  list<array<string, mixed>>  $lines  RequestedLine rows
     */
    public function __construct(
        public string $tenantId,
        public ?string $userId,
        public string $customerId,
        public ReturnChannel $channel,
        public string $sourceType,
        public string $sourceId,
        public array $lines,
        public ?string $legalEntityId = null,
        public ?string $notes = null,
        public bool $overrideWindow = false,
        public bool $mayOverrideWindow = false,
    ) {}
}
