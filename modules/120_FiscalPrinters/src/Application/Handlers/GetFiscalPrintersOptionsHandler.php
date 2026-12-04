<?php

declare(strict_types=1);

namespace Modules\FiscalPrinters\Application\Handlers;

use Modules\FiscalPrinters\Domain\Enums\DriverProtocol;
use Modules\FiscalPrinters\Domain\Enums\TerminalProvider;
use Modules\FiscalPrinters\Domain\Services\ItalianVatDepartments;
use Modules\FiscalPrinters\Domain\Services\SwissCashRounding;
use Modules\FiscalPrinters\Domain\Strategies\SwissPosReceiptStrategy;

/**
 * What the forms of the module need to offer: the drivers with the countries they serve and their payload format, the terminal providers, the default RT
 * VAT departments, the Swiss MWST rates and the cash rounding step.
 */
final readonly class GetFiscalPrintersOptionsHandler
{
    /**
     * @return array<string, mixed>
     */
    public function handle(): array
    {
        return [
            'drivers' => array_map(static fn (DriverProtocol $driver): array => [
                'value' => $driver->value, 'label_key' => 'FISCAL_PRINTERS.V.'.$driver->value, 'countries' => $driver->countries(), 'payload_format' => $driver->payloadFormat(),
            ], DriverProtocol::cases()),
            'countries' => ['IT', 'CH'],
            'terminal_providers' => TerminalProvider::values(),
            'vat_departments_default' => ItalianVatDepartments::Defaults,
            'swiss_vat_rates' => SwissPosReceiptStrategy::DisplayRates,
            'cash_rounding_step' => SwissCashRounding::Step,
        ];
    }
}
