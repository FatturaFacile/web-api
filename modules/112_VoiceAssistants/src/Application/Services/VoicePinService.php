<?php

declare(strict_types=1);

namespace Modules\VoiceAssistants\Application\Services;

use Illuminate\Support\Facades\DB;
use Illuminate\Support\Facades\Hash;
use Illuminate\Validation\ValidationException;
use Modules\VoiceAssistants\Models\VoiceAssistantAccountLinking;

/**
 * The personal Voice PIN: 4 to 6 digits, stored only as a hash, with a failed-attempt counter that locks the PIN after three mistakes and a short
 * elevation window that a valid PIN opens for the sensitive intents.
 */
final class VoicePinService
{
    public const string RESULT_VALID = 'valid';

    public const string RESULT_INVALID = 'invalid';

    public const string RESULT_LOCKED = 'locked';

    public const string RESULT_NOT_SET = 'not_set';

    public function __construct(private readonly VoiceAuditService $audit) {}

    /**
     * Sets or changes the PIN of a linking. Setting a PIN also clears a lockout and closes any open elevation window.
     */
    public function set(VoiceAssistantAccountLinking $linking, string $pin): VoiceAssistantAccountLinking
    {
        $this->assertWellFormed($pin);

        $changed = $linking->hasPin();

        $linking->forceFill([
            'voice_pin_hash' => Hash::make($pin),
            'pin_failed_attempts' => 0,
            'pin_locked_until' => null,
            'pin_set_at' => now(),
            'voice_pin_verified_until' => null,
        ])->save();

        $this->audit->linkingEvent($changed ? VoiceAuditService::PIN_CHANGED : VoiceAuditService::PIN_SET, $linking);

        return $linking;
    }

    /**
     * Removes the PIN: the sensitive intents stay blocked until a new one is set.
     */
    public function reset(VoiceAssistantAccountLinking $linking): VoiceAssistantAccountLinking
    {
        $linking->forceFill([
            'voice_pin_hash' => null,
            'pin_failed_attempts' => 0,
            'pin_locked_until' => null,
            'pin_set_at' => null,
            'voice_pin_verified_until' => null,
        ])->save();

        $this->audit->linkingEvent(VoiceAuditService::PIN_RESET, $linking);

        return $linking;
    }

    /**
     * Checks a spoken PIN. The row is locked while the counter moves, so two parallel attempts cannot both stay under the limit.
     *
     * @return array{result: string, attempts_left: int, locked_until: ?string}
     */
    public function verify(VoiceAssistantAccountLinking $linking, string $spokenPin): array
    {
        $outcome = DB::transaction(function () use ($linking, $spokenPin): array {
            /** @var VoiceAssistantAccountLinking $fresh */
            $fresh = VoiceAssistantAccountLinking::query()->lockForUpdate()->findOrFail($linking->id);
            $max = (int) config('voice_assistant.pin.max_failed_attempts', 3);

            if (! $fresh->hasPin()) {
                return ['result' => self::RESULT_NOT_SET, 'attempts_left' => 0, 'locked_until' => null, 'event' => null];
            }

            if ($fresh->isPinLocked()) {
                return ['result' => self::RESULT_LOCKED, 'attempts_left' => 0, 'locked_until' => $fresh->pin_locked_until?->toIso8601String(), 'event' => null];
            }

            if ($fresh->pin_locked_until !== null) {
                // The lockout has expired: start again with a clean counter.
                $fresh->forceFill(['pin_failed_attempts' => 0, 'pin_locked_until' => null]);
            }

            if ($this->matches($spokenPin, (string) $fresh->voice_pin_hash)) {
                $fresh->forceFill([
                    'pin_failed_attempts' => 0,
                    'pin_locked_until' => null,
                    'voice_pin_verified_until' => now()->addMinutes((int) config('voice_assistant.pin.elevation_minutes', 5)),
                ])->save();

                return ['result' => self::RESULT_VALID, 'attempts_left' => $max, 'locked_until' => null, 'event' => VoiceAuditService::PIN_VERIFIED];
            }

            $attempts = $fresh->pin_failed_attempts + 1;

            if ($attempts >= $max) {
                $until = now()->addMinutes((int) config('voice_assistant.pin.lockout_minutes', 15));
                $fresh->forceFill(['pin_failed_attempts' => $attempts, 'pin_locked_until' => $until, 'voice_pin_verified_until' => null])->save();

                return ['result' => self::RESULT_LOCKED, 'attempts_left' => 0, 'locked_until' => $until->toIso8601String(), 'event' => VoiceAuditService::PIN_LOCKED];
            }

            $fresh->forceFill(['pin_failed_attempts' => $attempts, 'voice_pin_verified_until' => null])->save();

            return ['result' => self::RESULT_INVALID, 'attempts_left' => $max - $attempts, 'locked_until' => null, 'event' => VoiceAuditService::PIN_FAILED];
        });

        $linking->refresh();

        if ($outcome['event'] !== null) {
            $this->audit->linkingEvent($outcome['event'], $linking);
        }

        return ['result' => $outcome['result'], 'attempts_left' => $outcome['attempts_left'], 'locked_until' => $outcome['locked_until']];
    }

    /**
     * Closes the elevation window (the user says "lock" or the link is revoked).
     */
    public function dropElevation(VoiceAssistantAccountLinking $linking): void
    {
        $linking->forceFill(['voice_pin_verified_until' => null])->save();
    }

    /**
     * A speaker platform turns "zero one two three" into the number 123: when the digits are shorter than the longest PIN, the zero padded forms are
     * tried as well. One spoken PIN is still one attempt against the counter.
     */
    private function matches(string $spoken, string $hash): bool
    {
        $digits = $this->normalise($spoken);

        if ($digits === '') {
            return false;
        }

        $min = (int) config('voice_assistant.pin.min_length', 4);
        $max = (int) config('voice_assistant.pin.max_length', 6);
        $candidates = [$digits];

        if ($digits[0] !== '0') {
            for ($length = max(strlen($digits) + 1, $min); $length <= $max; $length++) {
                $candidates[] = str_pad($digits, $length, '0', STR_PAD_LEFT);
            }
        }

        $matched = false;

        foreach ($candidates as $candidate) {
            $matched = Hash::check($candidate, $hash) || $matched; // no early exit: the time does not tell which form matched
        }

        return $matched;
    }

    /**
     * A PIN spoken to a speaker arrives as "1 2 3 4", "1-2-3-4" or "1234": only the digits count.
     */
    public function normalise(string $spoken): string
    {
        return preg_replace('/\D+/', '', $spoken) ?? '';
    }

    public function isWellFormed(string $pin): bool
    {
        $length = strlen($pin);

        return ctype_digit($pin)
            && $length >= (int) config('voice_assistant.pin.min_length', 4)
            && $length <= (int) config('voice_assistant.pin.max_length', 6);
    }

    private function assertWellFormed(string $pin): void
    {
        if (! $this->isWellFormed($pin)) {
            throw ValidationException::withMessages(['pin' => __('voice_assistant.errors.pin_format', [
                'min' => (int) config('voice_assistant.pin.min_length', 4),
                'max' => (int) config('voice_assistant.pin.max_length', 6),
            ])]);
        }
    }
}
