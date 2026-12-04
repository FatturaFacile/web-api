<?php

declare(strict_types=1);

namespace Modules\OmnichannelMessaging\Application\Queries;

use Carbon\CarbonInterface;
use Modules\OmnichannelMessaging\Domain\Enums\DeliveryStatus;
use Modules\OmnichannelMessaging\Domain\Enums\MessageDirection;
use Modules\OmnichannelMessaging\Domain\Enums\ThreadStatus;
use Modules\OmnichannelMessaging\Models\ConversationThread;
use Modules\OmnichannelMessaging\Models\MessageDeliveryLog;

/**
 * Delivery analytics of the company over a period (30 days by default): messages sent, delivered, read, replied and failed per channel, fallback SMS,
 * credits spent and the state of the inbox.
 */
final class GetOmnichannelAnalyticsQuery
{
    /**
     * @return array<string, mixed>
     */
    public function handle(?CarbonInterface $from = null, ?CarbonInterface $to = null): array
    {
        $from ??= now()->subDays(30)->startOfDay();
        $to ??= now()->endOfDay();

        $rows = MessageDeliveryLog::query()
            ->where('direction', MessageDirection::Outbound->value)
            ->where('is_system', false)
            ->whereBetween('created_at', [$from, $to])
            ->selectRaw($this->aggregates())
            ->addSelect('channel_type')
            ->groupBy('channel_type')
            ->get();

        $totals = ['sent' => 0, 'delivered' => 0, 'read' => 0, 'failed' => 0, 'replied' => 0, 'inbound' => 0, 'fallbacks' => 0, 'credits' => '0.0000'];
        $byChannel = [];

        foreach ($rows as $row) {
            $byChannel[] = [
                'channel_type' => (string) $row->channel_type->value,
                'sent' => (int) $row->getAttribute('sent_count'),
                'delivered' => (int) $row->getAttribute('delivered_count'),
                'read' => (int) $row->getAttribute('read_count'),
                'failed' => (int) $row->getAttribute('failed_count'),
            ];

            foreach (['sent', 'delivered', 'read', 'failed', 'replied', 'fallbacks'] as $key) {
                $totals[$key] += (int) $row->getAttribute($key.'_count');
            }

            $totals['credits'] = bcadd($totals['credits'], (string) ($row->getAttribute('credits_sum') ?? '0'), 4);
        }

        $totals['inbound'] = MessageDeliveryLog::query()
            ->where('direction', MessageDirection::Inbound->value)
            ->whereBetween('created_at', [$from, $to])
            ->count();

        return [
            'totals' => $totals,
            'by_channel' => $byChannel,
            'delivery_rate' => $this->rate($totals['delivered'], $totals['sent']),
            'read_rate' => $this->rate($totals['read'], $totals['delivered']),
            'open_threads' => ConversationThread::query()->whereIn('status', [ThreadStatus::Open->value, ThreadStatus::PendingCustomer->value])->count(),
            'unread_threads' => ConversationThread::query()->where('unread_count', '>', 0)->count(),
            'from' => $from->toIso8601String(),
            'to' => $to->toIso8601String(),
        ];
    }

    private function aggregates(): string
    {
        $failed = "'".DeliveryStatus::Failed->value."', '".DeliveryStatus::FallbackTriggered->value."'";

        return implode(', ', [
            "SUM(CASE WHEN delivery_status <> '".DeliveryStatus::Queued->value."' THEN 1 ELSE 0 END) AS sent_count",
            'SUM(CASE WHEN delivered_at IS NOT NULL THEN 1 ELSE 0 END) AS delivered_count',
            'SUM(CASE WHEN read_at IS NOT NULL THEN 1 ELSE 0 END) AS read_count',
            'SUM(CASE WHEN replied_at IS NOT NULL THEN 1 ELSE 0 END) AS replied_count',
            "SUM(CASE WHEN delivery_status IN ({$failed}) AND delivered_at IS NULL THEN 1 ELSE 0 END) AS failed_count",
            'SUM(CASE WHEN is_fallback_attempt THEN 1 ELSE 0 END) AS fallbacks_count',
            'SUM(cost_credits_used) AS credits_sum',
        ]);
    }

    private function rate(int $part, int $whole): float
    {
        return $whole === 0 ? 0.0 : round($part / $whole * 100, 1);
    }
}
