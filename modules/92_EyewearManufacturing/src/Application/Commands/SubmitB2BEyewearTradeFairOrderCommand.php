<?php

declare(strict_types=1);

namespace Modules\EyewearManufacturing\Application\Commands;

/**
 * Rapid B2B order taken at a showroom or trade fair, by variant or hang tag barcode.
 */
final readonly class SubmitB2BEyewearTradeFairOrderCommand
{
    public function __construct(
        public ?string $customerContactId = null,
        public ?string $campaign = null,
        public array $lines = [],
        public ?string $userId = null,
    ) {}

    /**
     * @param  array<string, mixed>  $data  validated request data
     */
    public static function fromArray(array $data, ?string $userId = null): self
    {
        return new self(
            customerContactId: isset($data['customer_contact_id']) && $data['customer_contact_id'] !== '' ? (string) $data['customer_contact_id'] : null,
            campaign: isset($data['campaign']) && $data['campaign'] !== '' ? (string) $data['campaign'] : null,
            lines: array_values((array) $data['lines']),
            userId: $userId,
        );
    }
}
