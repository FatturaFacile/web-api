<?php

declare(strict_types=1);

namespace Modules\ElectronicsRepair\Application\Services;

use Illuminate\Support\Carbon;
use Illuminate\Support\Facades\Crypt;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Str;
use Modules\ElectronicsRepair\Domain\Enums\WipeEvent;
use Modules\ElectronicsRepair\Domain\Enums\WipeTrigger;
use Modules\ElectronicsRepair\Domain\ValueObjects\UnlockPattern;
use Modules\ElectronicsRepair\Models\RepairTicket;
use Modules\ElectronicsRepair\Models\WipeLog;

/**
 * Ephemeral store of the unlock PIN / password and Android pattern of a customer device (GDPR / Swiss nLPD): encrypted with the application
 * cipher (AES-256) while the device is on the bench, revealed only to an authorised technician (every reveal is logged), and wiped for good at
 * pickup or when the invoice is issued. The wipe overwrites the stored cipher text with random data before it nulls the columns and writes the
 * immutable proof row.
 */
final class CredentialVault
{
    public function seal(RepairTicket $ticket, ?string $passcode, ?UnlockPattern $pattern): void
    {
        $ticket->ephemeral_encrypted_passcode = $passcode === null || $passcode === '' ? null : Crypt::encryptString($passcode);
        $ticket->ephemeral_encrypted_pattern = $pattern === null ? null : Crypt::encryptString($pattern->toJson());
    }

    /**
     * @return array{passcode: string|null, pattern: list<int>|null}
     */
    public function reveal(RepairTicket $ticket, ?string $actorId): array
    {
        $passcode = $ticket->ephemeral_encrypted_passcode === null ? null : Crypt::decryptString($ticket->ephemeral_encrypted_passcode);
        $rawPattern = $ticket->ephemeral_encrypted_pattern === null ? null : Crypt::decryptString($ticket->ephemeral_encrypted_pattern);
        /** @var list<int>|null $pattern */
        $pattern = $rawPattern === null ? null : json_decode($rawPattern, true, 8, JSON_THROW_ON_ERROR);

        $this->log($ticket, WipeEvent::VIEWED, WipeTrigger::TECHNICIAN, $actorId, $passcode !== null, $pattern !== null, Carbon::now());

        return ['passcode' => $passcode, 'pattern' => $pattern];
    }

    /**
     * Wipes the credentials of a ticket. Idempotent: a ticket that holds nothing is wiped once and a second call changes nothing.
     */
    public function wipe(RepairTicket $ticket, WipeTrigger $trigger, ?string $actorId): ?WipeLog
    {
        if ($ticket->passcode_wiped_at !== null && ! $ticket->hasStoredCredentials()) {
            return null;
        }

        return DB::transaction(function () use ($ticket, $trigger, $actorId): WipeLog {
            $hadPasscode = $ticket->ephemeral_encrypted_passcode !== null;
            $hadPattern = $ticket->ephemeral_encrypted_pattern !== null;
            $now = Carbon::now();

            if ($hadPasscode || $hadPattern) {
                RepairTicket::query()->whereKey($ticket->getKey())->update([
                    'ephemeral_encrypted_passcode' => $hadPasscode ? Str::random(strlen((string) $ticket->ephemeral_encrypted_passcode)) : null,
                    'ephemeral_encrypted_pattern' => $hadPattern ? Str::random(strlen((string) $ticket->ephemeral_encrypted_pattern)) : null,
                ]);
            }

            RepairTicket::query()->whereKey($ticket->getKey())->update([
                'ephemeral_encrypted_passcode' => null,
                'ephemeral_encrypted_pattern' => null,
                'passcode_wiped_at' => $now,
            ]);

            $ticket->forceFill(['ephemeral_encrypted_passcode' => null, 'ephemeral_encrypted_pattern' => null, 'passcode_wiped_at' => $now])->syncOriginal();

            return $this->log($ticket, WipeEvent::WIPED, $trigger, $actorId, $hadPasscode, $hadPattern, $now);
        });
    }

    private function log(RepairTicket $ticket, WipeEvent $event, WipeTrigger $trigger, ?string $actorId, bool $hadPasscode, bool $hadPattern, Carbon $at): WipeLog
    {
        $proof = hash_hmac('sha256', implode('|', [$ticket->getKey(), $event->value, $at->toIso8601String(), (int) $hadPasscode, (int) $hadPattern]), (string) config('app.key'));

        return WipeLog::query()->create([
            'tenant_id' => $ticket->tenant_id,
            'ticket_id' => $ticket->getKey(),
            'event' => $event->value,
            'trigger' => $trigger->value,
            'had_passcode' => $hadPasscode,
            'had_pattern' => $hadPattern,
            'proof_hash' => $proof,
            'actor_id' => $actorId,
            'occurred_at' => $at,
        ]);
    }
}
