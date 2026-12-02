<?php

declare(strict_types=1);

namespace Modules\TaxPaymentCompliance\Application\Commands;

/** Creates (no id) or changes (id) an F24 delegation: header, lines and credit offsets. */
final readonly class SaveOrUpdateF24DelegationCommand
{
    public function __construct(
        public array $data,
        public ?string $id = null,
        public ?string $userId = null,
    ) {}
}
