<?php

declare(strict_types=1);

namespace Modules\OutpatientSurgeryClinic\Application\Commands;

/**
 * Record a sterilisation cycle of an instrument kit.
 */
final readonly class SterilizeKitCommand
{
    /**
     * @param  array<string, mixed>  $data
     */
    public function __construct(
        public string $kitId,
        public array $data,
        public ?string $userId,
    ) {}
}
