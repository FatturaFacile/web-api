<?php

declare(strict_types=1);

namespace Modules\VoiceAssistants\Application\Handlers;

use Modules\VoiceAssistants\Application\Queries\GetExecutiveVoiceMorningBriefingQuery;
use Modules\VoiceAssistants\Application\Services\ExecutiveFinanceReader;
use Modules\VoiceAssistants\Application\Support\SpokenValue;

/**
 * Aggregates the real tenant data of the briefing and prepares both its structured JSON and the ordered text keys that the renderer turns into
 * spoken sentences. A section without data or without access is left out; when nothing is left the briefing says so.
 */
final class GetExecutiveVoiceMorningBriefingHandler
{
    public function __construct(private readonly ExecutiveFinanceReader $reader) {}

    /**
     * @return array{data: array<string, mixed>, speech: list<array{0: string, 1: array<string, mixed>}>}
     */
    public function handle(GetExecutiveVoiceMorningBriefingQuery $query): array
    {
        $user = $query->user;
        $liquidity = $this->reader->liquidity($user);
        $revenue = $this->reader->monthlyRevenue($user);
        $overdue = $this->reader->overdueReceivables($user, (int) config('voice_assistant.briefing.top_debtors', 3));
        $payables = $this->reader->upcomingPayables($user, (int) config('voice_assistant.briefing.payables_window_days', 7));
        $approvals = $this->reader->pendingApprovals($user);
        $currency = $this->reader->currency();

        $speech = [['briefing.intro', ['name' => (string) $user->name]]];

        if ($liquidity !== null) {
            $speech[] = ['briefing.cash', ['amount' => SpokenValue::money($liquidity['total'], $currency)]];
        }

        if ($revenue !== null) {
            $speech[] = ['briefing.revenue_'.$revenue['trend'], [
                'amount' => SpokenValue::money($revenue['current'], $currency),
                'previous' => SpokenValue::money($revenue['previous'], $currency),
                'percent' => $revenue['percent'] === null ? '' : SpokenValue::number(abs($revenue['percent'])),
            ]];
        }

        if ($overdue !== null && $overdue['count'] > 0) {
            $top = $overdue['debtors'][0] ?? null;
            $speech[] = ['briefing.overdue', [
                'count' => SpokenValue::number($overdue['count']),
                'amount' => SpokenValue::money($overdue['total'], $currency),
                'debtor' => $top['name'] ?? '',
            ]];
        }

        if ($payables !== null) {
            $speech[] = ['briefing.payables', [
                'count' => SpokenValue::number($payables['count']),
                'amount' => SpokenValue::money($payables['total'], $currency),
                'days' => SpokenValue::number($payables['days']),
            ]];
        }

        if ($approvals !== null) {
            $speech[] = ['briefing.approvals', ['count' => SpokenValue::number($approvals['pending'])]];
        }

        $hasContent = count($speech) > 1;

        if (! $hasContent) {
            $speech[] = ['briefing.nothing', []];
        } else {
            $speech[] = ['briefing.closing', []];
        }

        return [
            'data' => [
                'generated_at' => now()->toIso8601String(),
                'currency' => $currency,
                'liquidity' => $liquidity,
                'revenue' => $revenue,
                'overdue_receivables' => $overdue,
                'upcoming_payables' => $payables,
                'pending_approvals' => $approvals,
            ],
            'speech' => $speech,
        ];
    }
}
