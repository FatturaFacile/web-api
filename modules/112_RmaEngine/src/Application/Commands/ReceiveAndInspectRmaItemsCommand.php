<?php

declare(strict_types=1);

namespace Modules\RmaEngine\Application\Commands;

/**
 * Dock receipt and warehouse inspection of a return, from the web workbench or the mobile WMS scanner. Without dispositions the command only
 * receives the goods; with a disposition for every received line it also inspects them and books the stock effect.
 *
 * @phpstan-type InspectedLine array{line_id: string, received_qty?: string|int|float|null, disposition?: string|null, supplier_id?: string|null, warehouse_id?: string|null, notes?: string|null, photos?: list<array<string, mixed>>|null}
 */
final readonly class ReceiveAndInspectRmaItemsCommand
{
    public const string SourceWeb = 'web';

    public const string SourceWms = 'wms';

    /**
     * @param  list<array<string, mixed>>  $lines  InspectedLine rows; empty receives every approved line in full
     */
    public function __construct(
        public string $tenantId,
        public string $rmaId,
        public ?string $userId,
        public array $lines = [],
        public ?string $warehouseId = null,
        public string $source = self::SourceWeb,
    ) {}
}
