<?php

declare(strict_types=1);

namespace Modules\OmnichannelMessaging\Http\Middleware;

use Closure;
use Enterprise\MultiTenant\Scopes\TenantScope;
use Illuminate\Http\Request;
use Illuminate\Support\Str;
use Modules\OmnichannelMessaging\Models\OmnichannelMessagingAccount;
use Symfony\Component\HttpFoundation\Response;

/**
 * Authenticates the public callbacks of the providers before anything else runs. The account is found by the id in the URL and the request must carry
 * the proof the provider uses: Meta signs the body with HMAC-SHA256 (X-Hub-Signature-256), Telegram repeats the secret token
 * (X-Telegram-Bot-Api-Secret-Token), Twilio signs the URL and parameters with HMAC-SHA1 (X-Twilio-Signature), the other SMS gateways sign the body with
 * HMAC-SHA256 (X-Signature, optionally over "timestamp.body") or send the secret as X-Webhook-Token. The verified account is stored on the request.
 */
final class VerifyOmnichannelWebhookSignature
{
    public const string AccountAttribute = 'omnichannel.account';

    public function handle(Request $request, Closure $next): Response
    {
        $accountId = (string) $request->route('accountId');
        $account = Str::isUuid($accountId)
            ? OmnichannelMessagingAccount::query()->withoutGlobalScope(TenantScope::class)->where('is_active', true)->find($accountId)
            : null;

        if ($account === null) {
            return $this->refuse(Response::HTTP_NOT_FOUND, __('omnichannel_errors.webhook.unknown_account'));
        }

        $secret = (string) $account->webhook_secret;

        if ($secret === '' || ! $this->valid($request, $account, $secret)) {
            return $this->refuse(Response::HTTP_UNAUTHORIZED, __('omnichannel_errors.webhook.invalid_signature'));
        }

        $request->attributes->set(self::AccountAttribute, $account);

        return $next($request);
    }

    private function valid(Request $request, OmnichannelMessagingAccount $account, string $secret): bool
    {
        return match ($account->channel_type->family()) {
            'whatsapp' => $this->hubSignature($request, $secret),
            'telegram' => hash_equals($secret, (string) $request->header('X-Telegram-Bot-Api-Secret-Token', '')),
            default => $account->channel_type->value === 'sms_twilio' ? $this->twilioSignature($request, (string) $account->credential('auth_token')) : $this->genericSignature($request, $secret),
        };
    }

    private function hubSignature(Request $request, string $secret): bool
    {
        $header = (string) $request->header('X-Hub-Signature-256', '');

        return str_starts_with($header, 'sha256=') && hash_equals('sha256='.hash_hmac('sha256', $request->getContent(), $secret), $header);
    }

    private function twilioSignature(Request $request, string $authToken): bool
    {
        if ($authToken === '') {
            return false;
        }

        $params = $request->post();
        ksort($params);
        $data = $request->fullUrl();

        foreach ($params as $key => $value) {
            $data .= $key.(is_array($value) ? implode('', $value) : (string) $value);
        }

        return hash_equals(base64_encode(hash_hmac('sha1', $data, $authToken, true)), (string) $request->header('X-Twilio-Signature', ''));
    }

    private function genericSignature(Request $request, string $secret): bool
    {
        if (hash_equals($secret, (string) $request->header('X-Webhook-Token', ''))) {
            return true;
        }

        $signature = strtolower((string) $request->header('X-Signature', ''));

        if ($signature === '') {
            return false;
        }

        $timestamp = (string) $request->header('X-Timestamp', '');

        if ($timestamp !== '' && (! ctype_digit($timestamp) || abs(time() - (int) $timestamp) > (int) config('omnichannel.webhooks.tolerance_seconds', 300))) {
            return false;
        }

        $signed = $timestamp === '' ? $request->getContent() : $timestamp.'.'.$request->getContent();

        return hash_equals(hash_hmac('sha256', $signed, $secret), $signature);
    }

    private function refuse(int $status, string $detail): Response
    {
        return response()->json(['type' => 'https://httpstatuses.com/'.$status, 'title' => $detail, 'status' => $status, 'detail' => $detail], $status, ['Content-Type' => 'application/problem+json']);
    }
}
