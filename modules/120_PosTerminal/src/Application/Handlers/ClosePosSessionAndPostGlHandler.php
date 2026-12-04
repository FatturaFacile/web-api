<?php

declare(strict_types=1);

namespace Modules\PosTerminal\Application\Handlers;

use App\Models\PosSession;
use App\Services\Sales\DocumentNumberingService;
use Illuminate\Support\Facades\DB;
use Modules\PosTerminal\Application\Commands\ClosePosSessionAndPostGlCommand;
use Modules\PosTerminal\Application\Services\PosLedgerPoster;
use Modules\PosTerminal\Application\Services\PosReportService;
use Modules\PosTerminal\Application\Services\PosSessionService;
use Modules\PosTerminal\Domain\Enums\OrderStatus;
use Modules\PosTerminal\Domain\Enums\SessionStatus;
use Modules\PosTerminal\Domain\Exceptions\PosException;
use Modules\PosTerminal\Domain\Services\PosMoney;
use Modules\PosTerminal\Models\PosOrder;
use Modules\PosTerminal\Models\PosZReport;

/**
 * ClosePosSessionAndPostGlCommand: blind Z closure. The cashier enters the counted cash without having seen the expected cash; the session goes
 * closing_control → closed → posted_to_gl in one transaction, the difference is computed, the Z report stored and the prima nota posted
 * (sales by VAT rate, tender settlements and the cash over/short variance). Closing a closed session returns the stored report.
 */
final readonly class ClosePosSessionAndPostGlHandler
{
    public function __construct(
        private PosSessionService $sessions,
        private PosReportService $reports,
        private PosLedgerPoster $ledger,
        private DocumentNumberingService $numbering,
    ) {}

    /**
     * @return array{session: PosSession, report: PosZReport, expected_closing_cash: string, counted_closing_cash: string, cash_difference_amount: string, journal_entry_id: ?string}
     */
    public function handle(ClosePosSessionAndPostGlCommand $command): array
    {
        return DB::transaction(function () use ($command): array {
            $session = PosSession::query()->lockForUpdate()->find($command->posSessionId) ?? throw PosException::because('session_not_found', [], 404);

            if (SessionStatus::from((string) $session->status)->isFinal()) {
                return $this->result($session, PosZReport::query()->where('pos_session_id', $session->id)->firstOrFail());
            }

            $counted = PosMoney::norm($command->countedClosingCash);
            $this->assertDenominations($command->denominations, $counted);

            if (PosOrder::query()->where('pos_session_id', $session->id)->where('status', OrderStatus::PARKED->value)->exists()) {
                throw PosException::because('parked_orders_pending');
            }

            $expected = $this->sessions->expectedCash($session);
            $difference = PosMoney::sub($counted, $expected);

            if ($session->status === SessionStatus::OPEN->value) {
                $session->update(['status' => SessionStatus::CLOSING_CONTROL->value, 'closing_started_at' => now()]);
            }

            $session->update([
                'status' => SessionStatus::CLOSED->value,
                'closed_at' => now(),
                'closing_cash' => $counted,
                'expected_cash' => $expected,
                'cash_difference' => $difference,
                'notes' => $command->notes ?? $session->notes,
            ]);
            $session->refresh();

            $number = $this->numbering->next('pos_z_report')['number'];
            $journal = $this->ledger->post($session, $number, $difference, $command->userId);
            $payload = $this->reports->zPayload($session);

            if ($command->denominations !== null) {
                $payload['cash']['denominations'] = $command->denominations;
            }

            $report = PosZReport::create([
                'tenant_id' => $session->tenant_id,
                'pos_session_id' => $session->id,
                'pos_terminal_id' => $session->pos_terminal_id,
                'report_number' => $number,
                'payload' => $payload,
                'journal_entry_id' => $journal?->id,
                'generated_by' => $command->userId,
                'generated_at' => now(),
            ]);

            $session->update(['status' => SessionStatus::POSTED_TO_GL->value, 'journal_entry_id' => $journal?->id]);

            return $this->result($session->refresh(), $report);
        });
    }

    /**
     * @return array{session: PosSession, report: PosZReport, expected_closing_cash: string, counted_closing_cash: string, cash_difference_amount: string, journal_entry_id: ?string}
     */
    private function result(PosSession $session, PosZReport $report): array
    {
        return [
            'session' => $session,
            'report' => $report,
            'expected_closing_cash' => PosMoney::norm((string) $session->getRawOriginal('expected_cash')),
            'counted_closing_cash' => PosMoney::norm((string) $session->getRawOriginal('closing_cash')),
            'cash_difference_amount' => PosMoney::norm((string) $session->getRawOriginal('cash_difference')),
            'journal_entry_id' => $session->journal_entry_id === null ? null : (string) $session->journal_entry_id,
        ];
    }

    /**
     * The denomination count of the cashier must add up to the counted cash.
     *
     * @param  list<array{value: string, count: int}>|null  $denominations
     */
    private function assertDenominations(?array $denominations, string $counted): void
    {
        if ($denominations === null) {
            return;
        }

        $sum = '0.00';

        foreach ($denominations as $row) {
            $sum = PosMoney::add($sum, PosMoney::mul(PosMoney::norm($row['value']), (string) $row['count']));
        }

        if (PosMoney::cmp($sum, $counted) !== 0) {
            throw PosException::because('denomination_mismatch', ['counted' => $counted, 'sum' => $sum]);
        }
    }
}
