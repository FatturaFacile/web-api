<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\SelfBilling\Services;

use Modules\SupplierPortal\SelfBilling\Contracts\SalSourceInterface;
use Modules\SupplierPortal\SelfBilling\Contracts\SelfBillingSourceInterface;
use Modules\SupplierPortal\SelfBilling\Enums\SourceType;
use Modules\SupplierPortal\SelfBilling\Sources\ReceiptSource;

/**
 * The billing source of each source type of an agreement.
 */
final readonly class SelfBillingSourceRegistry
{
    public function __construct(private ReceiptSource $receipts, private SalSourceInterface $sal) {}

    public function for(SourceType $type): SelfBillingSourceInterface
    {
        return match ($type) {
            SourceType::Receipts => $this->receipts,
            SourceType::Sal => $this->sal,
        };
    }
}
