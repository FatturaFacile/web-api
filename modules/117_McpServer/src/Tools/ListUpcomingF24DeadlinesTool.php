<?php

declare(strict_types=1);

namespace Modules\McpServer\Tools;

use Modules\McpServer\Protocol\McpContext;
use Modules\Treasury\Models\F24Delegation;

final class ListUpcomingF24DeadlinesTool extends AbstractTool
{
    public function name(): string
    {
        return 'list_upcoming_f24_deadlines';
    }

    public function title(): string
    {
        return 'List upcoming F24 deadlines';
    }

    public function description(): string
    {
        return 'Lists the F24 tax payment forms not yet paid, with payment date and amount due, within the next days (overdue ones included on request).';
    }

    public function inputSchema(): array
    {
        return [
            'type' => 'object',
            'additionalProperties' => false,
            'properties' => [
                'days_ahead' => ['type' => 'integer', 'minimum' => 1, 'maximum' => 365, 'description' => 'Look-ahead window in days (default 60).'],
                'include_overdue' => ['type' => 'boolean', 'description' => 'Also list unpaid forms whose payment date has passed (default true).'],
            ],
        ];
    }

    public function execute(array $arguments, McpContext $context): array
    {
        $today = now()->startOfDay();
        $query = F24Delegation::query()
            ->where('status', '!=', F24Delegation::PAID)
            ->whereDate('payment_date', '<=', $today->copy()->addDays((int) ($arguments['days_ahead'] ?? 60)))
            ->orderBy('payment_date');

        if (($arguments['include_overdue'] ?? true) === false) {
            $query->whereDate('payment_date', '>=', $today);
        }

        $forms = $query->limit(100)->get();

        return [
            'as_of' => $today->toDateString(),
            'count' => $forms->count(),
            'total_payable' => number_format((float) $forms->sum('total_payable'), 2, '.', ''),
            'deadlines' => $forms->map(fn (F24Delegation $form): array => [
                'id' => $form->id,
                'payment_date' => $form->payment_date?->toDateString(),
                'overdue' => $form->payment_date !== null && $form->payment_date->lt($today),
                'status' => $form->status,
                'taxpayer' => $form->taxpayer_name,
                'total_debit' => (string) $form->total_debit,
                'total_credit' => (string) $form->total_credit,
                'total_payable' => (string) $form->total_payable,
            ])->all(),
        ];
    }
}
