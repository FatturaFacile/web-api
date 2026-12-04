<?php

declare(strict_types=1);

namespace Modules\FiscalPrinters\Application\Commands;

use Modules\FiscalPrinters\Domain\Enums\ReceiptDocumentType;

/**
 * Void (Annullo) or return (Reso) a receipt emitted earlier. A void takes back the whole receipt; a return takes back the given lines, or all of them.
 */
final readonly class VoidOrReturnFiscalReceiptCommand
{
    /**
     * @param  list<array<string, mixed>>|null  $lines
     */
    public function __construct(
        public string $originalEmissionId,
        public ReceiptDocumentType $documentType,
        public ?array $lines = null,
        public ?string $reason = null,
        public ?string $userId = null,
    ) {}
}
