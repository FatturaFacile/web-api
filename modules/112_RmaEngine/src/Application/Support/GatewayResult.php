<?php

declare(strict_types=1);

namespace Modules\RmaEngine\Application\Support;

/**
 * What an integration port (credit note issuer, replacement order, gift card, refund payment ...) produced: the id and the human readable
 * reference of the document, an amount when money is involved, and free context for the workbench.
 */
final readonly class GatewayResult
{
    /**
     * @param  array<string, mixed>  $meta
     */
    public function __construct(
        public ?string $documentId,
        public ?string $reference,
        public ?string $amount = null,
        public array $meta = [],
    ) {}
}
