<?php

declare(strict_types=1);

namespace App\Services\Auth;

use App\Models\MobileDeviceSession;
use App\Models\PushApprovalRequest;
use App\Models\User;
use App\Services\Mobile\MobilePushService;
use Illuminate\Database\Eloquent\Builder;
use Illuminate\Support\Collection;

/**
 * The mobile push approval second factor (Mod 114). A user enables it on a registered mobile device; at sign-in the
 * web client asks for an approval, the phone receives a push and shows the pending request, and the user approves it
 * by choosing the number displayed on the sign-in screen. An approval is bound to the challenge of one login, lives
 * two minutes, and is consumed once.
 */
final class PushApprovals
{
    /** Seconds an approval request stays open. */
    public const TTL_SECONDS = 120;

    /** Wrong numbers tolerated before the request is denied. */
    private const MAX_WRONG_NUMBERS = 3;

    public function __construct(private readonly MobilePushService $push) {}

    /**
     * Whether the user has a live mobile device that can approve sign-ins.
     */
    public function isEnabled(User $user): bool
    {
        return $this->devices($user)->exists();
    }

    /**
     * @return Builder<MobileDeviceSession>
     */
    private function devices(User $user): Builder
    {
        return MobileDeviceSession::withoutGlobalScopes()
            ->where('user_id', $user->id)
            ->where('is_revoked', false)
            ->where('push_approval_enabled', true)
            ->whereNotNull('push_token');
    }

    /**
     * Lets the registered device of the user approve sign-ins. False when the device is unknown, revoked or cannot
     * receive pushes.
     */
    public function enable(User $user, string $deviceId): bool
    {
        $device = MobileDeviceSession::withoutGlobalScopes()
            ->where('user_id', $user->id)
            ->where('device_id', $deviceId)
            ->where('is_revoked', false)
            ->whereNotNull('push_token')
            ->first();

        if ($device === null) {
            return false;
        }

        $device->forceFill(['push_approval_enabled' => true])->save();

        return true;
    }

    public function disable(User $user): void
    {
        MobileDeviceSession::withoutGlobalScopes()->where('user_id', $user->id)->update(['push_approval_enabled' => false]);
        PushApprovalRequest::query()->where('user_id', $user->id)->where('status', PushApprovalRequest::STATUS_PENDING)->delete();
    }

    /**
     * Opens (or returns the open) approval request of a login challenge and pushes it to the devices of the user.
     */
    public function request(User $user, ?string $tenantId, string $challengeToken): PushApprovalRequest
    {
        $hash = self::hash($challengeToken);

        $open = PushApprovalRequest::query()
            ->where('user_id', $user->id)
            ->where('challenge_hash', $hash)
            ->where('status', PushApprovalRequest::STATUS_PENDING)
            ->where('expires_at', '>', now())
            ->first();

        if ($open !== null) {
            return $open;
        }

        $request = PushApprovalRequest::query()->create([
            'user_id' => $user->id,
            'tenant_id' => $tenantId,
            'challenge_hash' => $hash,
            'match_number' => random_int(10, 99),
            'status' => PushApprovalRequest::STATUS_PENDING,
            'expires_at' => now()->addSeconds(self::TTL_SECONDS),
        ]);

        $this->push->sendToUser((string) $user->id, __('two_factor.push.title'), __('two_factor.push.body'), [
            'type' => 'login_approval',
            'request_id' => $request->id,
        ], ['priority' => 'high']);

        return $request;
    }

    /**
     * The request named by the id, only for the challenge of the login that opened it.
     */
    public function find(User $user, string $requestId, string $challengeToken): ?PushApprovalRequest
    {
        return PushApprovalRequest::query()
            ->whereKey($requestId)
            ->where('user_id', $user->id)
            ->where('challenge_hash', self::hash($challengeToken))
            ->first();
    }

    /**
     * The state a client polls: pending, approved, denied or expired.
     */
    public function state(PushApprovalRequest $request): string
    {
        if ($request->consumed_at !== null) {
            return 'expired';
        }

        if ($request->status === PushApprovalRequest::STATUS_PENDING && $request->isExpired()) {
            return 'expired';
        }

        return $request->status;
    }

    /**
     * The requests the phone of the user has to answer.
     *
     * @return Collection<int, PushApprovalRequest>
     */
    public function pending(User $user): Collection
    {
        return PushApprovalRequest::query()
            ->where('user_id', $user->id)
            ->where('status', PushApprovalRequest::STATUS_PENDING)
            ->where('expires_at', '>', now())
            ->orderByDesc('created_at')
            ->get();
    }

    /**
     * The answer of the user on the phone. An approval needs the number shown on the sign-in screen; after three wrong
     * numbers the request is denied. Returns the outcome: approved, denied, wrong_number or unknown.
     */
    public function decide(User $user, string $requestId, bool $approve, ?int $number): string
    {
        $request = PushApprovalRequest::query()->whereKey($requestId)->where('user_id', $user->id)->first();

        if ($request === null || $request->status !== PushApprovalRequest::STATUS_PENDING || $request->isExpired()) {
            return 'unknown';
        }

        if (! $approve) {
            $request->forceFill(['status' => PushApprovalRequest::STATUS_DENIED, 'decided_at' => now()])->save();

            return 'denied';
        }

        if ($number !== $request->match_number) {
            $request->failed_attempts++;

            if ($request->failed_attempts >= self::MAX_WRONG_NUMBERS) {
                $request->status = PushApprovalRequest::STATUS_DENIED;
                $request->decided_at = now();
            }

            $request->save();

            return 'wrong_number';
        }

        $request->forceFill(['status' => PushApprovalRequest::STATUS_APPROVED, 'decided_at' => now()])->save();

        return 'approved';
    }

    /**
     * Spends an approval at the end of the challenge: true once, for an approved, live request of this challenge.
     */
    public function consume(User $user, string $requestId, string $challengeToken): bool
    {
        $request = $this->find($user, $requestId, $challengeToken);

        if ($request === null || $request->status !== PushApprovalRequest::STATUS_APPROVED || $request->consumed_at !== null || $request->isExpired()) {
            return false;
        }

        return PushApprovalRequest::query()
            ->whereKey($request->id)
            ->whereNull('consumed_at')
            ->update(['consumed_at' => now()]) === 1;
    }

    private static function hash(string $challengeToken): string
    {
        return hash('sha256', $challengeToken);
    }
}
