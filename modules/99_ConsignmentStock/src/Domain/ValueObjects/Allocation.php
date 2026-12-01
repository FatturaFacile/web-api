<?php

declare(strict_types=1);

namespace Modules\ConsignmentStock\Domain\ValueObjects;

/** A quantity taken from one lot position by the FIFO allocation. */
final readonly class Allocation
{
    public function __construct(
        public string $lotId,
        public string $productId,
        public float $quantity,
        public float $unitPrice,
        public float $taxRate,
        public ?string $ddtNumber,
        public ?string $ddtDate,
        public ?string $batchOrSerialNumber,
    ) {}

    public function netAmount(): float
    {
        return round($this->quantity * $this->unitPrice, 2);
    }

    /**
     * @return array<string, mixed>
     */
    public function toArray(): array
    {
        return [
            'lot_position_id' => $this->lotId,
            'ddt_number' => $this->ddtNumber,
            'ddt_date' => $this->ddtDate,
            'quantity' => $this->quantity,
            'unit_price' => $this->unitPrice,
            'tax_rate' => $this->taxRate,
            'batch_or_serial_number' => $this->batchOrSerialNumber,
        ];
    }
}
