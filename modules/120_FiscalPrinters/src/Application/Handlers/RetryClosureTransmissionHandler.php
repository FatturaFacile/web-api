<?php

declare(strict_types=1);

namespace Modules\FiscalPrinters\Application\Handlers;

use Modules\FiscalPrinters\Application\Commands\RetryClosureTransmissionCommand;
use Modules\FiscalPrinters\Application\Services\ClosureLedgerPoster;
use Modules\FiscalPrinters\Application\Services\ClosureTransmitter;
use Modules\FiscalPrinters\Application\Services\CorrispettiviRegisterWriter;
use Modules\FiscalPrinters\Domain\Exceptions\FiscalComplianceException;
use Modules\FiscalPrinters\Models\DailyCorrispettiviClosure;
use Modules\FiscalPrinters\Models\FiscalPrinterDevice;

/**
 * Sends a Pending or Rejected Italian closure to the Agenzia delle Entrate again through the channel of its device, and completes the register
 * entry and the ledger posting a failed first attempt left out. Nothing is sent twice: an `Accepted` or `Transmitted` closure is refused.
 */
final readonly class RetryClosureTransmissionHandler
{
    public function __construct(
        private ClosureTransmitter $transmitter,
        private CorrispettiviRegisterWriter $register,
        private ClosureLedgerPoster $ledger,
    ) {}

    /**
     * @throws FiscalComplianceException
     */
    public function handle(RetryClosureTransmissionCommand $command): DailyCorrispettiviClosure
    {
        $closure = DailyCorrispettiviClosure::query()->findOrFail($command->closureId);
        $device = FiscalPrinterDevice::query()->findOrFail($closure->fiscal_device_id);

        if ($device->country_code !== 'IT' || ! $closure->transmission_status->canRetry()) {
            throw FiscalComplianceException::invalid('closure', 'closure_not_retryable');
        }

        if (! $this->transmitter->canSend($device)) {
            throw FiscalComplianceException::invalid('closure', 'ade_not_configured');
        }

        $closure = $this->transmitter->transmit($closure, $device);

        if ($closure->corrispettivi_register_entry_id === null) {
            $closure->forceFill(['corrispettivi_register_entry_id' => $this->register->register($closure)])->save();
        }

        if ($closure->journal_entry_id === null) {
            $journalId = $this->ledger->post($closure, $command->userId);

            if ($journalId !== null) {
                $closure->forceFill(['journal_entry_id' => $journalId])->save();
            }
        }

        return $closure->refresh();
    }
}
