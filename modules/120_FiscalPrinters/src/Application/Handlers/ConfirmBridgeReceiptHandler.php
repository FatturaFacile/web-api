<?php

declare(strict_types=1);

namespace Modules\FiscalPrinters\Application\Handlers;

use Modules\FiscalPrinters\Application\Commands\ConfirmBridgeReceiptCommand;
use Modules\FiscalPrinters\Application\Services\FiscalReceiptIssuer;
use Modules\FiscalPrinters\Domain\Exceptions\FiscalComplianceException;
use Modules\FiscalPrinters\Models\FiscalReceiptEmission;

/**
 * Finishes the emission of a device behind the local bridge: the bridge sends back what the printer answered and the receipt gets its numbers.
 */
final readonly class ConfirmBridgeReceiptHandler
{
    public function __construct(private FiscalReceiptIssuer $issuer) {}

    /**
     * @throws FiscalComplianceException
     */
    public function handle(ConfirmBridgeReceiptCommand $command): FiscalReceiptEmission
    {
        return $this->issuer->confirm(FiscalReceiptEmission::query()->findOrFail($command->emissionId), $command->rawDeviceResponse);
    }
}
