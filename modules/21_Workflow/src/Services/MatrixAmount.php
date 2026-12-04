<?php

declare(strict_types=1);

namespace Modules\Workflow\Services;

use App\Domain\Procurement\Rfq\Contracts\ExchangeRateResolverInterface;

/**
 * The amount of a document as the approval matrix sees it: the amount in the functional currency (what tiers without a
 * currency are compared with) and, when known, the amount in the currency of the document, so a tier written in another
 * currency (e.g. a CHF tier for an EUR requisition) is compared after converting with the tenant exchange rates.
 */
final readonly class MatrixAmount
{
    public function __construct(
        public string $functional,
        public ?string $document = null,
        public ?string $documentCurrency = null,
        public string $tenantId = '',
    ) {}

    /**
     * The amount to compare with a tier written in the given currency (null = functional currency).
     */
    public function inTierCurrency(?string $tierCurrency, ?ExchangeRateResolverInterface $rates): string
    {
        $target = $tierCurrency !== null ? strtoupper(trim($tierCurrency)) : '';
        $source = $this->documentCurrency !== null ? strtoupper(trim($this->documentCurrency)) : '';

        if ($target === '' || $this->document === null || $source === '') {
            return $this->functional;
        }

        if ($source === $target) {
            return $this->document;
        }

        if ($rates === null) {
            return $this->functional;
        }

        return bcmul($this->document, $rates->resolveRate($this->tenantId, $source, $target), 4);
    }
}
