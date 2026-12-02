<?php

declare(strict_types=1);

namespace Modules\DynamicMultiCurrencyPricing\Application\Services;

use Modules\DynamicMultiCurrencyPricing\Domain\Enums\MarginDocumentType;
use Modules\Pricing\Contracts\ForeignCurrencyMarginGate;
use Modules\Quoting\Infrastructure\Models\CpqQuote;

/**
 * Binds the margin protection guard to the pricing guardrail: quotes (`sales_quote`) and sales orders (`sales_order`) are checked before they are
 * approved, accepted, issued (CPQ proposals, `cpq_quote`) or confirmed; any other document type passes.
 */
final class ForeignCurrencyMarginGateAdapter implements ForeignCurrencyMarginGate
{
    public function __construct(private readonly MarginProtectionGuardService $guard) {}

    public function assertDocumentAllowed(string $documentType, object $document): void
    {
        $type = match ($documentType) {
            'sales_quote', 'cpq_quote' => MarginDocumentType::QUOTE,
            'sales_order' => MarginDocumentType::SALES_ORDER,
            default => null,
        };

        if ($type === null) {
            return;
        }

        // A CPQ proposal (module Quoting) has its own lines; the guard reads them through a plain document.
        $this->guard->assertDocumentAllowed($type, $document instanceof CpqQuote ? $this->guard->cpqDocument($document) : $document);
    }
}
