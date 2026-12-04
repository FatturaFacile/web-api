<?php

declare(strict_types=1);

namespace Modules\Inventory\DTOs;

final readonly class CarrierRate
{
    public function __construct(
        public string $serviceCode,
        public string $serviceName,
        public string $amount,
        public string $currency,
        public ?int $transitDays = null,
        public ?string $estimatedDelivery = null
    ) {}

    /**
     * @return array<string, mixed>
     */
    public function toArray(): array
    {
        return [
            'service_code' => $this->serviceCode,
            'service_name' => $this->serviceName,
            'amount' => $this->amount,
            'currency' => $this->currency,
            'transit_days' => $this->transitDays,
            'estimated_delivery' => $this->estimatedDelivery,
        ];
    }
}
