<?php

declare(strict_types=1);

namespace Modules\PagoPaEbillHub\Application\Commands;

use Illuminate\Support\Facades\DB;
use Modules\PagoPaEbillHub\Application\Services\DebtPositionSettlement;
use Modules\PagoPaEbillHub\Application\Services\PagoPaCollectionPoster;
use Modules\PagoPaEbillHub\Domain\Enums\ReceiptStatus;
use Modules\PagoPaEbillHub\Domain\Exceptions\HubException;
use Modules\PagoPaEbillHub\Infrastructure\Parsers\RtParser;
use Modules\PagoPaEbillHub\Models\PagoPaDebtPosition;
use Modules\PagoPaEbillHub\Models\PagoPaInstallment;
use Modules\PagoPaEbillHub\Models\PagoPaIntermediaryConfig;
use Modules\PagoPaEbillHub\Models\PagoPaRtReceipt;

/**
 * Processes a real-time receipt: the receipt is stored once (the same IUV and payment context never create two), matched to its debt position or
 * installment, the position becomes `paid_rt` (or `partially_paid`) and the collection is booked immediately in the Prima Nota through the sales engine.
 * A receipt that cannot be matched, or whose amount does not fit the open balance, is kept as a discrepancy for review and posts nothing.
 */
final class IngestPagoPaRtReceiptHandler
{
    public function __construct(
        private readonly RtParser $parser,
        private readonly PagoPaCollectionPoster $poster,
        private readonly DebtPositionSettlement $settlement,
    ) {}

    /**
     * @throws HubException payload_invalid, config_not_found, config_required
     */
    public function handle(IngestPagoPaRtReceiptCommand $command): PagoPaRtReceipt
    {
        $data = $this->parser->parse($command->payload, $command->format);
        $config = $this->config($command->configId, $data['iuv']);

        $existing = PagoPaRtReceipt::query()->where('config_id', $config->id)->where('iuv', $data['iuv'])->where('ccp', $data['ccp'])->first();

        if ($existing !== null) {
            return $existing;
        }

        return DB::transaction(function () use ($command, $data, $config): PagoPaRtReceipt {
            [$position, $installment] = $this->locate($config, $data['iuv']);

            $receipt = PagoPaRtReceipt::query()->create([
                'tenant_id' => $config->tenant_id,
                'config_id' => $config->id,
                'debt_position_id' => $position?->id,
                'installment_id' => $installment?->id,
                'iuv' => $data['iuv'],
                'notice_number' => $data['notice_number'] ?? ($installment !== null ? $installment->notice_number : $position?->notice_number),
                'ccp' => $data['ccp'],
                'psp_id' => $data['psp_id'],
                'psp_name' => $data['psp_name'],
                'payment_channel' => $data['payment_channel'],
                'paid_amount_cents' => $data['paid_amount_cents'],
                'fee_cents' => $data['fee_cents'],
                'payment_timestamp' => $data['payment_timestamp'],
                'raw_payload' => $command->payload,
                'reconciliation_status' => ReceiptStatus::Pending,
                'created_by' => $command->userId,
            ]);

            if ($position === null) {
                return $receipt;
            }

            $expected = $installment !== null ? $installment->amount_cents - $installment->paid_amount_cents : $position->outstandingCents();

            if ($data['paid_amount_cents'] <= 0 || $data['paid_amount_cents'] > max($expected, $position->outstandingCents()) || ! $this->settlement->canReceive($position)) {
                $receipt->forceFill(['reconciliation_status' => ReceiptStatus::Discrepancy])->save();

                return $receipt;
            }

            $posted = $this->poster->post($position, $data['paid_amount_cents'], $data['payment_timestamp'], 'PAGOPA-'.$data['iuv'].'-'.$data['ccp']);
            $this->settlement->apply($position, $installment, $data['paid_amount_cents']);

            $receipt->forceFill([
                'payment_id' => $posted['payment_id'] ?? null,
                'ledger_entry_id' => $posted['ledger_entry_id'] ?? null,
                'reconciliation_status' => $data['paid_amount_cents'] === $expected ? ReceiptStatus::Matched : ReceiptStatus::Discrepancy,
            ])->save();

            return $receipt;
        });
    }

    /**
     * @throws HubException config_not_found, config_required
     */
    private function config(?string $configId, string $iuv): PagoPaIntermediaryConfig
    {
        if ($configId !== null) {
            return PagoPaIntermediaryConfig::query()->find($configId) ?? throw HubException::because('config_not_found', [], 404);
        }

        $position = PagoPaDebtPosition::query()->where('iuv', $iuv)->first()
            ?? PagoPaInstallment::query()->where('iuv', $iuv)->first()?->debtPosition;

        if ($position === null) {
            throw HubException::because('config_required');
        }

        return PagoPaIntermediaryConfig::query()->findOrFail($position->config_id);
    }

    /**
     * @return array{0: PagoPaDebtPosition|null, 1: PagoPaInstallment|null}
     */
    private function locate(PagoPaIntermediaryConfig $config, string $iuv): array
    {
        $position = PagoPaDebtPosition::query()->where('config_id', $config->id)->where('iuv', $iuv)->lockForUpdate()->first();

        if ($position !== null) {
            return [$position, null];
        }

        $installment = PagoPaInstallment::query()->where('iuv', $iuv)->whereHas('debtPosition', static fn ($query) => $query->where('config_id', $config->id))->lockForUpdate()->first();

        return $installment === null ? [null, null] : [PagoPaDebtPosition::query()->lockForUpdate()->find($installment->debt_position_id), $installment];
    }
}
