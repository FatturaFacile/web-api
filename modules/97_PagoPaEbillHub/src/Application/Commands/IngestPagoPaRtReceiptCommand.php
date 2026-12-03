<?php

declare(strict_types=1);

namespace Modules\PagoPaEbillHub\Application\Commands;

/**
 * A telematic receipt (RT) received as a callback or uploaded by the user: the raw payload (XML or JSON) and, when the caller knows it, the creditor
 * institution it belongs to (the webhook slug and the upload form do; otherwise it is found from the IUV).
 */
final readonly class IngestPagoPaRtReceiptCommand
{
    public function __construct(
        public string $payload,
        public string $format = 'xml',
        public ?string $configId = null,
        public ?string $userId = null,
    ) {}
}
