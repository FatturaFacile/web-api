<?php

declare(strict_types=1);

namespace Modules\PagoPaEbillHub\Application\Commands;

use App\Models\BankStatementLine;
use App\Models\Payment;
use Illuminate\Support\Carbon;
use Illuminate\Support\Facades\DB;
use Modules\PagoPaEbillHub\Application\Services\DebtPositionSettlement;
use Modules\PagoPaEbillHub\Application\Services\PagoPaCollectionPoster;
use Modules\PagoPaEbillHub\Domain\Enums\FdrStatus;
use Modules\PagoPaEbillHub\Domain\Enums\InstallmentStatus;
use Modules\PagoPaEbillHub\Domain\Enums\PaymentStatus;
use Modules\PagoPaEbillHub\Domain\Exceptions\HubException;
use Modules\PagoPaEbillHub\Infrastructure\Parsers\FdrParser;
use Modules\PagoPaEbillHub\Models\PagoPaDebtPosition;
use Modules\PagoPaEbillHub\Models\PagoPaFdrFlow;
use Modules\PagoPaEbillHub\Models\PagoPaFdrFlowItem;
use Modules\PagoPaEbillHub\Models\PagoPaInstallment;
use Modules\PagoPaEbillHub\Models\PagoPaIntermediaryConfig;
use Modules\PagoPaEbillHub\Models\PagoPaRtReceipt;

/**
 * Three-way reconciliation of a daily PSP reporting flow (FDR) with the receipts (RT) and the bank statement:
 *
 *  1. every payment line of the flow (IUV) is matched to its debt position or installment and checked against the receipt (amount, revoked payments);
 *  2. a settled payment whose receipt never arrived is booked now in the Prima Nota, so no open receivable is left behind;
 *  3. the cumulative wire (IUR) is looked up in the incoming bank statement lines (camt.053 / CBI) and its amount compared with the settled total;
 *  4. a clean flow closes: the bank credit is marked reconciled, the payments point to it and the positions become `reconciled_fdr`. Any difference
 *     (declared total, line amounts, revoked or unknown payments, bank amount) is kept on the flow as a discrepancy with its amount and reasons.
 */
final class ReconcilePagoPaFdrFlowWithBankStatementHandler
{
    private const array REFERENCE_COLUMNS = ['reference', 'description', 'remittance_information', 'bank_reference', 'entry_reference', 'qr_reference', 'customer_reference'];

    public function __construct(
        private readonly FdrParser $parser,
        private readonly PagoPaCollectionPoster $poster,
        private readonly DebtPositionSettlement $settlement,
    ) {}

    /**
     * @throws HubException payload_invalid, config_not_found, config_required, flow_not_found, bank_line_not_found
     */
    public function handle(ReconcilePagoPaFdrFlowWithBankStatementCommand $command): PagoPaFdrFlow
    {
        $flow = $command->payload !== null ? $this->import($command) : $this->existing($command);

        return DB::transaction(function () use ($flow, $command): PagoPaFdrFlow {
            $flow = PagoPaFdrFlow::query()->lockForUpdate()->findOrFail($flow->id);
            $flow->load('items');
            $notes = [];

            $settled = $this->matchItems($flow, $notes);
            $line = $this->bankLine($flow, $command->bankStatementLineId);
            $this->bookMissingCollections($flow, $line);

            $discrepancy = $flow->total_amount_cents - $settled;

            if ($discrepancy !== 0) {
                $notes[] = ['code' => 'declared_total_differs', 'declared_cents' => $flow->total_amount_cents, 'lines_cents' => $settled];
            }

            $status = FdrStatus::Imported;

            if ($line !== null) {
                $gross = (int) round(((float) $line->amount + (float) $line->fee_amount) * 100);
                $bankDifference = $gross - $settled;

                if ($bankDifference !== 0) {
                    $notes[] = ['code' => 'bank_amount_differs', 'bank_cents' => $gross, 'lines_cents' => $settled];
                    $discrepancy = $bankDifference;
                }

                $status = $bankDifference === 0 ? ($notes === [] ? FdrStatus::ReconciledLedger : FdrStatus::MatchedIur) : FdrStatus::Discrepancy;
            } elseif ($notes !== []) {
                $status = FdrStatus::Discrepancy;
            }

            $flow->forceFill([
                'matched_bank_transaction_id' => $line?->id,
                'reconciliation_status' => $status,
                'discrepancy_cents' => $discrepancy,
                'discrepancy_notes' => $notes === [] ? null : $notes,
                'reconciled_at' => $status === FdrStatus::ReconciledLedger ? now() : null,
            ])->save();

            if ($status === FdrStatus::ReconciledLedger) {
                $this->close($flow, $line);
            }

            return $flow->refresh()->load('items');
        });
    }

    /**
     * @throws HubException payload_invalid, config_not_found, config_required
     */
    private function import(ReconcilePagoPaFdrFlowWithBankStatementCommand $command): PagoPaFdrFlow
    {
        $data = $this->parser->parse((string) $command->payload, $command->format);

        if ($command->configId === null) {
            throw HubException::because('config_required');
        }

        $config = PagoPaIntermediaryConfig::query()->find($command->configId) ?? throw HubException::because('config_not_found', [], 404);
        $existing = PagoPaFdrFlow::query()->where('config_id', $config->id)->where('flow_id', $data['flow_id'])->first();

        if ($existing !== null) {
            return $existing;
        }

        return DB::transaction(function () use ($data, $config, $command): PagoPaFdrFlow {
            $flow = PagoPaFdrFlow::query()->create([
                'tenant_id' => $config->tenant_id,
                'config_id' => $config->id,
                'flow_id' => $data['flow_id'],
                'flow_date' => $data['flow_date'],
                'psp_id' => $data['psp_id'],
                'psp_name' => $data['psp_name'],
                'iur' => $data['iur'],
                'regulation_date' => $data['regulation_date'],
                'total_payments_count' => $data['total_payments_count'],
                'total_amount_cents' => $data['total_amount_cents'],
                'raw_payload' => $command->payload,
                'reconciliation_status' => FdrStatus::Imported,
                'created_by' => $command->userId,
            ]);

            foreach ($data['items'] as $item) {
                PagoPaFdrFlowItem::query()->create([
                    'tenant_id' => $config->tenant_id,
                    'fdr_flow_id' => $flow->id,
                    'iuv' => $item['iuv'],
                    'iur' => $item['iur'],
                    'paid_amount_cents' => $item['paid_amount_cents'],
                    'outcome_code' => $item['outcome_code'],
                    'settlement_date' => $item['settlement_date'],
                    'match_status' => 'unmatched',
                ]);
            }

            return $flow;
        });
    }

    /**
     * @throws HubException flow_not_found
     */
    private function existing(ReconcilePagoPaFdrFlowWithBankStatementCommand $command): PagoPaFdrFlow
    {
        return PagoPaFdrFlow::query()->find((string) $command->flowId) ?? throw HubException::because('flow_not_found', [], 404);
    }

    /**
     * Matches every line to its position, installment and receipt, and returns the cents settled by the lines that really paid.
     *
     * @param  list<array<string, mixed>>  $notes
     */
    private function matchItems(PagoPaFdrFlow $flow, array &$notes): int
    {
        $settled = 0;

        foreach ($flow->items as $item) {
            [$position, $installment] = $this->locate($flow->config_id, $item->iuv);

            if ($position === null) {
                $item->forceFill(['match_status' => 'unmatched', 'debt_position_id' => null, 'installment_id' => null])->save();
                $notes[] = ['code' => 'unknown_iuv', 'iuv' => $item->iuv];

                continue;
            }

            $receipt = PagoPaRtReceipt::query()->where('config_id', $flow->config_id)->where('iuv', $item->iuv)->latest('payment_timestamp')->first();
            $status = 'matched';

            if (! $item->isSettled()) {
                $status = 'revoked';
                $notes[] = ['code' => 'payment_revoked', 'iuv' => $item->iuv];

                if ($receipt !== null) {
                    $notes[] = ['code' => 'receipt_for_revoked_payment', 'iuv' => $item->iuv];
                }
            } else {
                $settled += $item->paid_amount_cents;
                $expected = $receipt !== null ? $receipt->paid_amount_cents : ($installment !== null ? $installment->amount_cents : $position->amount_cents);

                if ($item->paid_amount_cents !== $expected) {
                    $status = 'amount_mismatch';
                    $notes[] = ['code' => 'line_amount_differs', 'iuv' => $item->iuv, 'line_cents' => $item->paid_amount_cents, 'expected_cents' => $expected];
                }
            }

            $item->forceFill(['match_status' => $status, 'debt_position_id' => $position->id, 'installment_id' => $installment?->id])->save();
        }

        return $settled;
    }

    /**
     * A settled payment without receipt: the collection is booked from the reporting flow (the bank credit is the evidence), so the receivable is closed.
     */
    private function bookMissingCollections(PagoPaFdrFlow $flow, ?BankStatementLine $line): void
    {
        foreach ($flow->items as $item) {
            if ($item->match_status !== 'matched' || ! $item->isSettled() || $item->debt_position_id === null) {
                continue;
            }

            $hasReceipt = PagoPaRtReceipt::query()->where('config_id', $flow->config_id)->where('iuv', $item->iuv)->exists();

            if ($hasReceipt) {
                continue;
            }

            $position = PagoPaDebtPosition::query()->lockForUpdate()->find($item->debt_position_id);
            $installment = $item->installment_id !== null ? PagoPaInstallment::query()->find($item->installment_id) : null;

            $reference = 'PAGOPA-FDR-'.$item->iur.'-'.$item->iuv;

            // Re-running the reconciliation never books (or counts) a collection twice.
            if ($position === null || ! $this->settlement->canReceive($position) || ($installment !== null && $installment->status === InstallmentStatus::Paid) || Payment::query()->where('reference', $reference)->exists()) {
                continue;
            }

            $paidAt = Carbon::parse($item->settlement_date ?? $flow->regulation_date ?? $flow->flow_date);
            $this->poster->post($position, $item->paid_amount_cents, $paidAt, $reference, $line?->id, $line?->bank_account_id);
            $this->settlement->apply($position, $installment, $item->paid_amount_cents);
        }
    }

    /**
     * The credit of the cumulative wire: the one the user chose, otherwise the unreconciled incoming line that carries the IUR.
     *
     * @throws HubException bank_line_not_found
     */
    private function bankLine(PagoPaFdrFlow $flow, ?string $overrideId): ?BankStatementLine
    {
        if ($overrideId !== null) {
            return BankStatementLine::query()->where('direction', BankStatementLine::CREDIT)->find($overrideId) ?? throw HubException::because('bank_line_not_found', [], 404);
        }

        if ($flow->matched_bank_transaction_id !== null) {
            $kept = BankStatementLine::query()->find($flow->matched_bank_transaction_id);

            if ($kept !== null) {
                return $kept;
            }
        }

        $needle = '%'.mb_strtolower($flow->iur).'%';

        return BankStatementLine::query()
            ->where('direction', BankStatementLine::CREDIT)
            ->where(static function ($query) use ($needle): void {
                foreach (self::REFERENCE_COLUMNS as $column) {
                    $query->orWhereRaw("LOWER(COALESCE({$column}, '')) LIKE ?", [$needle]);
                }
            })
            ->where(static fn ($query) => $query->whereNull('matched_document_id')->orWhere('matched_document_id', $flow->id))
            ->orderBy('reconciled')
            ->first();
    }

    /**
     * The flow is clean: the credit is reconciled, the payments point to it and the positions are closed against the reporting flow.
     */
    private function close(PagoPaFdrFlow $flow, BankStatementLine $line): void
    {
        $line->forceFill([
            'reconciled' => true,
            'reconciled_status' => 'matched',
            'reconciled_amount' => $line->amount,
            'reconciliation_type' => 'pagopa_fdr',
            'matched_document_id' => $flow->id,
        ])->save();

        $paymentIds = PagoPaRtReceipt::query()
            ->where('config_id', $flow->config_id)
            ->whereIn('iuv', $flow->items->pluck('iuv'))
            ->whereNotNull('payment_id')
            ->pluck('payment_id');

        if ($paymentIds->isNotEmpty()) {
            Payment::query()->whereIn('id', $paymentIds)->whereNull('bank_statement_line_id')
                ->update(['bank_statement_line_id' => $line->id, 'bank_account_id' => $line->bank_account_id]);
        }

        foreach ($flow->items as $item) {
            if ($item->match_status !== 'matched' || $item->debt_position_id === null) {
                continue;
            }

            PagoPaDebtPosition::query()->whereKey($item->debt_position_id)->where('payment_status', PaymentStatus::PaidRt->value)
                ->update(['payment_status' => PaymentStatus::ReconciledFdr->value]);
        }
    }

    /**
     * @return array{0: PagoPaDebtPosition|null, 1: PagoPaInstallment|null}
     */
    private function locate(string $configId, string $iuv): array
    {
        $position = PagoPaDebtPosition::query()->where('config_id', $configId)->where('iuv', $iuv)->first();

        if ($position !== null) {
            return [$position, null];
        }

        $installment = PagoPaInstallment::query()->where('iuv', $iuv)->whereHas('debtPosition', static fn ($query) => $query->where('config_id', $configId))->first();

        return $installment === null ? [null, null] : [PagoPaDebtPosition::query()->find($installment->debt_position_id), $installment];
    }
}
