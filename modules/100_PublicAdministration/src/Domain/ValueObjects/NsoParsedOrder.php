<?php

declare(strict_types=1);

namespace Modules\PublicAdministration\Domain\ValueObjects;

use Modules\PublicAdministration\Domain\Enums\NsoCycle;
use Modules\PublicAdministration\Domain\Enums\NsoDocumentKind;

/**
 * A UBL 2.1 document of the NSO ordering cycle read from its XML: the header, the parties, the references (CIG, CUP, agreement code) and the lines.
 *
 * @phpstan-type Line array{line_id: string, description: ?string, item_name: ?string, quantity: string, unit_code: ?string, unit_price: string, line_total: string, vat_rate: string, aic_code: ?string, dm_code: ?string, cpv_code: ?string, gtin: ?string, supplier_item_code: ?string, buyer_item_code: ?string, cig: ?string, cup: ?string}
 */
final readonly class NsoParsedOrder
{
    /**
     * @param  array<string, ?string>  $buyer  name, vat, fiscal_code, ipa_code, endpoint_id
     * @param  array<string, ?string>  $delivery  name, street, postal_code, city, country, requested_date
     * @param  list<Line>  $lines
     */
    public function __construct(
        public NsoDocumentKind $kind,
        public NsoCycle $cycle,
        public string $orderId,
        public string $issueDate,
        public ?string $relatedOrderId,
        public string $currency,
        public ?string $note,
        public array $buyer,
        public ?string $supplierEndpointId,
        public ?string $supplierVat,
        public array $delivery,
        public ?string $commessa,
        public ?string $cig,
        public ?string $cup,
        public string $totalNet,
        public string $totalGross,
        public array $lines,
    ) {}

    public function triplet(): NsoTriplet
    {
        return new NsoTriplet($this->orderId, $this->issueDate, $this->buyer['endpoint_id'] ?? null, $this->commessa);
    }
}
