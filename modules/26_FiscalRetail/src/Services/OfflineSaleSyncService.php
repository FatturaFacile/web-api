<?php

declare(strict_types=1);

namespace Modules\FiscalRetail\Services;

use App\Models\PosSale;
use App\Models\PosSession;
use Illuminate\Database\UniqueConstraintViolationException;
use Illuminate\Support\Carbon;
use Illuminate\Support\Facades\DB;
use Illuminate\Validation\ValidationException;
use Modules\FiscalRetail\Models\RetailSyncConflict;

/**
 * Takes in the sales a till made while it was offline (or retried after a timeout). Every sale carries a `client_uuid`
 * made by the till: sending the same sale again returns the sale already registered instead of a second one, so a retry
 * is always safe. The receipt number is given by the server when the sale is taken in, in the order the till made the
 * sales; the number printed offline is kept as `offline_receipt_number`.
 *
 * A sale the server cannot accept (its session was closed meanwhile, the session is unknown, the payments no longer
 * add up) is not lost: it is kept as a conflict for a manager, who discards it or books it on an open session.
 */
final class OfflineSaleSyncService
{
    public const int MaxBatch = 200;

    public function __construct(private readonly TicketService $tickets) {}

    /**
     * @param  list<array<string, mixed>>  $sales
     * @return list<array{client_uuid: string, status: string, sale_id: string|null, receipt_number: string|null, conflict_id: string|null, reason: string|null}>
     */
    public function batch(array $sales, ?string $terminalId = null): array
    {
        usort($sales, static fn (array $a, array $b): int => strcmp((string) ($a['offline_created_at'] ?? ''), (string) ($b['offline_created_at'] ?? '')));

        return array_map(fn (array $sale): array => $this->ingest($sale, $terminalId), $sales);
    }

    /**
     * @param  array<string, mixed>  $payload
     * @return array{client_uuid: string, status: string, sale_id: string|null, receipt_number: string|null, conflict_id: string|null, reason: string|null}
     */
    public function ingest(array $payload, ?string $terminalId = null, bool $retryConflict = false): array
    {
        $uuid = (string) $payload['client_uuid'];

        $existing = PosSale::query()->where('client_uuid', $uuid)->first();

        if ($existing !== null) {
            return $this->result($uuid, 'duplicate', $existing);
        }

        $conflict = RetailSyncConflict::query()->where('client_uuid', $uuid)->first();

        if ($conflict !== null && ! $retryConflict) {
            return $this->result($uuid, 'conflict', null, $conflict);
        }

        $session = PosSession::query()->find($payload['pos_session_id'] ?? null);

        if ($session === null) {
            return $this->result($uuid, 'conflict', null, $this->conflict($payload, $terminalId, 'session_not_found', __('pos.sync_session_not_found')));
        }

        if ($session->status !== 'open') {
            return $this->result($uuid, 'conflict', null, $this->conflict($payload, $terminalId, 'session_closed', __('pos.session_closed')));
        }

        try {
            $sale = DB::transaction(function () use ($session, $payload, $uuid): PosSale {
                $sale = $this->tickets->create($session, $payload);
                $sale->forceFill([
                    'client_uuid' => $uuid,
                    'offline_receipt_number' => $payload['offline_receipt_number'] ?? null,
                    'offline_created_at' => isset($payload['offline_created_at']) ? Carbon::parse((string) $payload['offline_created_at']) : null,
                    'synced_at' => now(),
                ])->save();

                return $sale;
            });
        } catch (UniqueConstraintViolationException) {
            // The same sale arrived twice at the same time: the other request won.
            return $this->result($uuid, 'duplicate', PosSale::query()->where('client_uuid', $uuid)->firstOrFail());
        } catch (ValidationException $e) {
            $message = (string) collect($e->errors())->flatten()->first();

            return $this->result($uuid, 'conflict', null, $this->conflict($payload, $terminalId, 'invalid_payload', $message));
        }

        $conflict?->update(['resolved_at' => now()]);

        return $this->result($uuid, 'created', $sale);
    }

    /**
     * Settles a conflict: `discard` closes it for good, `reassign` books the sale on an open session.
     */
    public function resolve(RetailSyncConflict $conflict, string $action, ?string $note, ?string $userId, ?string $sessionId = null): RetailSyncConflict
    {
        if ($conflict->resolved_at !== null) {
            throw ValidationException::withMessages(['action' => __('pos.sync_conflict_resolved')]);
        }

        if ($action === 'reassign') {
            $payload = ['pos_session_id' => $sessionId] + $conflict->payload;
            $outcome = $this->ingest($payload, $conflict->pos_terminal_id, true);

            if ($outcome['status'] === 'conflict') {
                throw ValidationException::withMessages(['pos_session_id' => (string) ($outcome['reason'] ?? __('pos.session_closed'))]);
            }
        }

        $conflict->update([
            'resolution' => $note ?? $action,
            'resolved_at' => now(),
            'resolved_by' => $userId,
        ]);

        return $conflict->refresh();
    }

    /**
     * @param  array<string, mixed>  $payload
     */
    private function conflict(array $payload, ?string $terminalId, string $reason, string $message): RetailSyncConflict
    {
        return RetailSyncConflict::query()->updateOrCreate(
            ['client_uuid' => (string) $payload['client_uuid']],
            ['pos_terminal_id' => $terminalId, 'reason' => $reason, 'message' => mb_substr($message, 0, 255), 'payload' => $payload, 'resolved_at' => null],
        );
    }

    /**
     * @return array{client_uuid: string, status: string, sale_id: string|null, receipt_number: string|null, conflict_id: string|null, reason: string|null}
     */
    private function result(string $uuid, string $status, ?PosSale $sale, ?RetailSyncConflict $conflict = null): array
    {
        return [
            'client_uuid' => $uuid,
            'status' => $status,
            'sale_id' => $sale !== null ? (string) $sale->id : null,
            'receipt_number' => $sale?->receipt_number,
            'conflict_id' => $conflict !== null ? (string) $conflict->id : null,
            'reason' => $conflict?->message,
        ];
    }
}
