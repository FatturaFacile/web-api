<?php

declare(strict_types=1);

namespace Modules\FiscalPrinters\Domain\ValueObjects;

/**
 * One line of a fiscal receipt. Like the commercial documents of the point of sale the unit price is net of VAT: the VAT is added on the line
 * net, and the receipt shows the gross amounts, which are what a fiscal device sells.
 */
final readonly class ReceiptLine
{
    public function __construct(
        public string $description,
        public string $quantity,
        public string $unitPrice,
        public string $taxRate,
        public ?string $vatNature = null,
    ) {}

    /**
     * @param  array<string, mixed>  $line
     */
    public static function fromArray(array $line): self
    {
        $nature = $line['vat_nature'] ?? null;

        return new self(
            description: (string) ($line['description'] ?? ''),
            quantity: (string) ($line['quantity'] ?? '1'),
            unitPrice: (string) ($line['unit_price'] ?? '0'),
            taxRate: (string) ($line['tax_rate'] ?? '0'),
            vatNature: is_string($nature) && $nature !== '' ? strtoupper($nature) : null,
        );
    }

    public function net(): string
    {
        return bcround(bcmul($this->quantity, $this->unitPrice, 6), 2);
    }

    public function tax(): string
    {
        return bcround(bcdiv(bcmul($this->net(), $this->taxRate, 6), '100', 6), 2);
    }

    public function gross(): string
    {
        return bcadd($this->net(), $this->tax(), 2);
    }
}
