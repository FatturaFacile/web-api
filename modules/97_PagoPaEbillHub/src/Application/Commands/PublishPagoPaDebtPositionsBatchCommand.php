<?php

declare(strict_types=1);

namespace Modules\PagoPaEbillHub\Application\Commands;

/**
 * Publishes a batch of debt positions to the national node: existing drafts (`ids`) and positions to open on the spot for invoices (`invoiceIds`).
 */
final readonly class PublishPagoPaDebtPositionsBatchCommand
{
    /**
     * @param  list<string>  $ids
     * @param  list<string>  $invoiceIds
     */
    public function __construct(
        public string $configId,
        public array $ids = [],
        public array $invoiceIds = [],
        public bool $notifyAppIo = false,
        public ?string $userId = null,
    ) {}
}
