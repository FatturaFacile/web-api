<?php

declare(strict_types=1);

namespace Modules\PosTerminal\Application\Services;

use App\Models\PosSession;
use App\Models\PosTerminal;
use Illuminate\Database\UniqueConstraintViolationException;
use Illuminate\Support\Facades\DB;
use Modules\PosTerminal\Domain\Enums\CashMovementType;
use Modules\PosTerminal\Domain\Enums\OrderStatus;
use Modules\PosTerminal\Domain\Enums\SessionStatus;
use Modules\PosTerminal\Domain\Enums\TenderType;
use Modules\PosTerminal\Domain\Exceptions\PosException;
use Modules\PosTerminal\Domain\Services\PosMoney;
use Modules\PosTerminal\Models\PosCashMovement;
use Modules\PosTerminal\Models\PosPaymentLine;

/**
 * Cashier sessions and the cash drawer: opening (one session at a time per terminal), mid-shift cash in, cash out and safe drops, the
 * cash the drawer should hold, and the start of the blind closure.
 */
final readonly class PosSessionService
{
    public function open(PosTerminal $terminal, string $openingCashFloat, ?string $clientUuid, string $userId): PosSession
    {
        return DB::transaction(function () use ($terminal, $openingCashFloat, $clientUuid, $userId): PosSession {
            $terminal = PosTerminal::query()->lockForUpdate()->findOrFail($terminal->id);

            if ($clientUuid !== null && ($existing = PosSession::query()->where('client_offline_uuid', $clientUuid)->first()) instanceof PosSession) {
                return $existing;
            }

            if (! $terminal->is_active) {
                throw PosException::because('terminal_inactive');
            }

            if ($terminal->warehouse_id === null) {
                throw PosException::because('terminal_without_warehouse');
            }

            $holding = PosSession::query()
                ->where('pos_terminal_id', $terminal->id)
                ->whereIn('status', [SessionStatus::OPEN->value, SessionStatus::CLOSING_CONTROL->value])
                ->exists();

            if ($holding) {
                throw PosException::because('session_already_open', ['terminal' => (string) $terminal->terminal_code]);
            }

            return PosSession::create([
                'tenant_id' => $terminal->tenant_id,
                'pos_terminal_id' => $terminal->id,
                'user_id' => $userId,
                'opened_at' => now(),
                'opening_float' => PosMoney::norm($openingCashFloat),
                'total_sales' => '0.00',
                'status' => SessionStatus::OPEN->value,
                'client_offline_uuid' => $clientUuid,
            ]);
        });
    }

    /**
     * Records a cash in, cash out or safe drop. Idempotent per `client_offline_uuid`: a movement queued offline and sent twice is stored once.
     *
     * @param  array{client_offline_uuid: string, type: string, amount: string, reason?: ?string, reference?: ?string, occurred_at?: ?string}  $data
     * @return array{movement: PosCashMovement, created: bool}
     */
    public function recordMovement(PosSession $session, array $data, ?string $userId): array
    {
        $existing = PosCashMovement::query()->where('client_offline_uuid', $data['client_offline_uuid'])->first();

        if ($existing instanceof PosCashMovement) {
            return ['movement' => $existing, 'created' => false];
        }

        try {
            return DB::transaction(function () use ($session, $data, $userId): array {
                $session = PosSession::query()->lockForUpdate()->findOrFail($session->id);

                if ($session->status !== SessionStatus::OPEN->value) {
                    throw PosException::because('session_not_open');
                }

                $type = CashMovementType::from($data['type']);
                $amount = PosMoney::norm($data['amount']);

                if (! PosMoney::isPositive($amount)) {
                    throw PosException::because('invalid_amount');
                }

                if ($type->sign() < 0 && PosMoney::cmp($this->expectedCash($session), $amount) < 0) {
                    throw PosException::because('cash_drawer_insufficient', ['available' => $this->expectedCash($session)]);
                }

                $movement = PosCashMovement::create([
                    'tenant_id' => $session->tenant_id,
                    'pos_session_id' => $session->id,
                    'client_offline_uuid' => $data['client_offline_uuid'],
                    'user_id' => $userId,
                    'type' => $type,
                    'amount' => $amount,
                    'reason' => $data['reason'] ?? null,
                    'reference' => $data['reference'] ?? null,
                    'occurred_at' => $data['occurred_at'] ?? now(),
                ]);

                return ['movement' => $movement, 'created' => true];
            });
        } catch (UniqueConstraintViolationException) {
            return ['movement' => PosCashMovement::query()->where('client_offline_uuid', $data['client_offline_uuid'])->firstOrFail(), 'created' => false];
        }
    }

    /**
     * The cash the drawer should hold: opening float + cash received for the orders (net of the change) + cash in − cash out − safe drops.
     */
    public function expectedCash(PosSession $session): string
    {
        $parts = $this->cashParts($session);

        return PosMoney::sub(PosMoney::add(PosMoney::add($parts['opening_cash_float'], $parts['cash_sales']), $parts['cash_in']), PosMoney::add($parts['cash_out'], $parts['safe_drops']));
    }

    /**
     * @return array{opening_cash_float: string, cash_sales: string, cash_in: string, cash_out: string, safe_drops: string}
     */
    public function cashParts(PosSession $session): array
    {
        $cashSales = (string) PosPaymentLine::query()
            ->where('tender_type', TenderType::CASH->value)
            ->whereHas('order', static fn ($query) => $query
                ->where('pos_session_id', $session->id)
                ->whereIn('status', [OrderStatus::PAID->value, OrderStatus::INVOICED->value]))
            ->sum('amount');

        $movement = static fn (CashMovementType $type): string => PosMoney::norm((string) PosCashMovement::query()
            ->where('pos_session_id', $session->id)
            ->where('type', $type->value)
            ->sum('amount'));

        return [
            'opening_cash_float' => PosMoney::norm((string) $session->getRawOriginal('opening_float')),
            'cash_sales' => PosMoney::norm($cashSales),
            'cash_in' => $movement(CashMovementType::CASH_IN),
            'cash_out' => $movement(CashMovementType::CASH_OUT),
            'safe_drops' => $movement(CashMovementType::SAFE_DROP),
        ];
    }

    /**
     * Starts the blind closure: no new order or movement, and the expected cash stays hidden from the cashier.
     */
    public function beginClosing(PosSession $session): PosSession
    {
        return DB::transaction(function () use ($session): PosSession {
            $session = PosSession::query()->lockForUpdate()->findOrFail($session->id);

            if ($session->status === SessionStatus::CLOSING_CONTROL->value) {
                return $session;
            }

            if ($session->status !== SessionStatus::OPEN->value) {
                throw PosException::because('session_not_open');
            }

            $session->update(['status' => SessionStatus::CLOSING_CONTROL->value, 'closing_started_at' => now()]);

            return $session->refresh();
        });
    }
}
