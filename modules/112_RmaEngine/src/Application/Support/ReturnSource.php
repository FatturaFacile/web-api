<?php

declare(strict_types=1);

namespace Modules\RmaEngine\Application\Support;

use Illuminate\Support\Carbon;
use Modules\RmaEngine\Domain\Enums\FiscalCountry;

/**
 * The original sale a return refers to, whatever its kind (invoice, sales order or POS receipt), normalised for the eligibility rules.
 * Every line carries the price the customer paid per unit net of VAT, with the line discount applied.
 */
final readonly class ReturnSource
{
    public const string Invoice = 'invoice';

    public const string SalesOrder = 'sales_order';

    public const string PosSale = 'pos_sale';

    /**
     * @param  array<string, array{id: string, product_id: string, description: string, quantity: string, unit_price: string, tax_rate: string}>  $lines  keyed by source line id
     */
    public function __construct(
        public string $type,
        public string $id,
        public string $number,
        public Carbon $date,
        public ?string $customerId,
        public FiscalCountry $country,
        public string $currency,
        public array $lines,
        public ?string $invoiceId = null,
        public ?string $status = null,
    ) {}
}
