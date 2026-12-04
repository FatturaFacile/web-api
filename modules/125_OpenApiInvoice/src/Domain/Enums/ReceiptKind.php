<?php

declare(strict_types=1);

namespace Modules\OpenApiInvoice\Domain\Enums;

use InvalidArgumentException;

/**
 * Receipts (IT-receipts) and e-receipts (IT-e-receipts, the RT/PEM flow with stores and cashiers).
 */
enum ReceiptKind: string
{
    case Receipt = 'receipt';
    case EReceipt = 'e_receipt';

    public function path(): string
    {
        return match ($this) {
            self::Receipt => '/IT-receipts',
            self::EReceipt => '/IT-e-receipts',
        };
    }

    /**
     * The URL segment of the module API (`receipt` / `e-receipt`).
     */
    public function segment(): string
    {
        return match ($this) {
            self::Receipt => 'receipt',
            self::EReceipt => 'e-receipt',
        };
    }

    public static function fromSegment(string $segment): self
    {
        return match ($segment) {
            'receipt' => self::Receipt,
            'e-receipt' => self::EReceipt,
            default => throw new InvalidArgumentException("Unknown receipt kind [{$segment}]."),
        };
    }

    /**
     * @return list<string>
     */
    public static function segments(): array
    {
        return ['receipt', 'e-receipt'];
    }
}
