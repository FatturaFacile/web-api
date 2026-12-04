<?php

declare(strict_types=1);

namespace Modules\OpenApiInvoice\Domain\Enums;

/**
 * Invoicing domains of the API. WW (worldwide) only transmits invoices: it has no company configuration.
 */
enum OpenApiCountry: string
{
    case Italy = 'IT';
    case France = 'FR';
    case Germany = 'DE';
    case Belgium = 'BE';
    case Worldwide = 'WW';

    public function hasConfigurations(): bool
    {
        return $this !== self::Worldwide;
    }

    public function configurationsPath(): string
    {
        return '/'.$this->value.'-configurations';
    }

    public function invoicesPath(): string
    {
        return '/'.$this->value.'-invoices';
    }

    /**
     * Callback events a configuration of this country can bind (the `api_configurations[].event` enum of the spec).
     *
     * @return list<string>
     */
    public function callbackEvents(): array
    {
        return match ($this) {
            self::Italy => ['receipt', 'receipt-credentials', 'receipt-retry', 'receipt-error', 'customer-invoice', 'supplier-invoice'],
            self::France => ['customer-invoice', 'supplier-invoice', 'formal-agreement'],
            self::Germany, self::Belgium => ['customer-invoice', 'supplier-invoice'],
            self::Worldwide => [],
        };
    }

    /**
     * @return list<string>
     */
    public static function values(): array
    {
        return array_map(static fn (self $case): string => $case->value, self::cases());
    }

    /**
     * @return list<string>
     */
    public static function configurable(): array
    {
        return array_values(array_map(static fn (self $case): string => $case->value, array_filter(self::cases(), static fn (self $case): bool => $case->hasConfigurations())));
    }
}
