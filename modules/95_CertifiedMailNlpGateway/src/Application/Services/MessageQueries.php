<?php

declare(strict_types=1);

namespace Modules\CertifiedMailNlpGateway\Application\Services;

use Illuminate\Contracts\Pagination\LengthAwarePaginator;
use Illuminate\Database\Eloquent\Builder;
use Modules\CertifiedMailNlpGateway\Domain\Enums\LinkedEntityType;
use Modules\CertifiedMailNlpGateway\Domain\Enums\SignatureStatus;
use Modules\CertifiedMailNlpGateway\Domain\Exceptions\CertifiedMailException;
use Modules\CertifiedMailNlpGateway\Models\CertifiedMessage;
use Modules\CertifiedMailNlpGateway\Models\ExtractedLegalDeadline;

/**
 * Read side of the certified inbox: the filtered, sorted and paged list of messages and the deadlines, with the full detail of one message.
 */
final class MessageQueries
{
    /**
     * @param  array<string, mixed>  $filters
     * @return LengthAwarePaginator<int, CertifiedMessage>
     */
    public function paginate(array $filters, int $perPage): LengthAwarePaginator
    {
        $query = CertifiedMessage::query()->with(['account:id,name,address'])->withCount('attachments');
        $this->filter($query, $filters);

        $sort = (string) ($filters['sort'] ?? '-received_at');
        $column = ltrim($sort, '-');
        $column = in_array($column, ['received_at', 'next_due_at', 'created_at', 'amount'], true) ? $column : 'received_at';
        $query->orderBy($column, str_starts_with($sort, '-') ? 'desc' : 'asc');

        return $query->orderByDesc('id')->paginate($perPage);
    }

    public function find(string $id): CertifiedMessage
    {
        return CertifiedMessage::query()->with(['account', 'attachments', 'receipts', 'deadlines'])->find($id) ?? throw CertifiedMailException::notFound('message_not_found');
    }

    /**
     * @param  array<string, mixed>  $filters
     * @return LengthAwarePaginator<int, ExtractedLegalDeadline>
     */
    public function deadlines(array $filters, int $perPage): LengthAwarePaginator
    {
        return ExtractedLegalDeadline::query()->with('message:id,subject')
            ->when(isset($filters['urgency_level']), static fn ($query) => $query->where('urgency_level', $filters['urgency_level']))
            ->when(isset($filters['status']), static fn ($query) => $query->where('status', $filters['status']))
            ->when(isset($filters['message_id']), static fn ($query) => $query->where('certified_message_id', $filters['message_id']))
            ->when(isset($filters['due_from']), static fn ($query) => $query->where('due_at', '>=', $filters['due_from'].' 00:00:00'))
            ->when(isset($filters['due_to']), static fn ($query) => $query->where('due_at', '<=', $filters['due_to'].' 23:59:59'))
            ->orderBy('due_at')->orderBy('id')
            ->paginate($perPage);
    }

    /**
     * @param  Builder<CertifiedMessage>  $query
     * @param  array<string, mixed>  $filters
     */
    private function filter(Builder $query, array $filters): void
    {
        foreach (['account_id' => 'certified_mail_account_id', 'direction' => 'direction', 'provider_type' => 'provider_type', 'act_category' => 'act_category', 'urgency_level' => 'urgency_level', 'triage_status' => 'triage_status', 'preservation_state' => 'preservation_state', 'signature_status' => 'signature_status', 'assigned_user_id' => 'assigned_user_id'] as $key => $column) {
            if (isset($filters[$key]) && $filters[$key] !== '') {
                $query->where($column, $filters[$key]);
            }
        }

        $type = isset($filters['linked_entity_type']) ? LinkedEntityType::tryFrom((string) $filters['linked_entity_type']) : null;

        if ($type !== null) {
            isset($filters['linked_entity_id']) ? $query->where($type->column(), $filters['linked_entity_id']) : $query->whereNotNull($type->column());
        }

        if (isset($filters['date_from'])) {
            $query->where('received_at', '>=', $filters['date_from'].' 00:00:00');
        }

        if (isset($filters['date_to'])) {
            $query->where('received_at', '<=', $filters['date_to'].' 23:59:59');
        }

        if (filter_var($filters['escalated'] ?? false, FILTER_VALIDATE_BOOLEAN)) {
            $query->where('escalation_level', '>', 0)->whereNull('acknowledged_at');
        }

        if (filter_var($filters['unverified_signature'] ?? false, FILTER_VALIDATE_BOOLEAN)) {
            $query->where('signature_status', '!=', SignatureStatus::Valid->value);
        }

        $term = trim((string) ($filters['q'] ?? ''));

        if ($term !== '') {
            $like = '%'.mb_strtolower(str_replace(['%', '_'], ['\%', '\_'], $term)).'%';
            $query->where(static function (Builder $q) use ($like): void {
                foreach (['subject', 'from_address', 'summary', 'case_reference', 'issuing_authority', 'tax_id', 'body_text'] as $column) {
                    $q->orWhereRaw('LOWER('.$column.') LIKE ?', [$like]);
                }

                $q->orWhereHas('attachments', static fn (Builder $attachments) => $attachments->whereRaw('LOWER(extracted_text) LIKE ?', [$like]));
            });
        }
    }
}
