<?php

declare(strict_types=1);

namespace Modules\CollaborationWorkspace\Infrastructure\Security;

/**
 * The signing protocol of Slack: X-Slack-Signature is "v0=" plus the HMAC-SHA256, keyed with the signing secret of the app, of "v0:{timestamp}:{raw body}".
 * A request older (or newer) than the replay window is refused, so a captured request cannot be sent again.
 */
final class SlackSignatureVerifier
{
    public const string MissingHeaders = 'missing_headers';

    public const string StaleTimestamp = 'stale_timestamp';

    public const string BadSignature = 'bad_signature';

    public const string NotConfigured = 'not_configured';

    /**
     * The signature Slack would send.
     */
    public function sign(string $secret, string $timestamp, string $body): string
    {
        return 'v0='.hash_hmac('sha256', 'v0:'.$timestamp.':'.$body, $secret);
    }

    /**
     * @return string|null null when the request is authentic, otherwise the reason it is refused
     */
    public function failure(?string $signature, ?string $timestamp, string $body, ?int $now = null): ?string
    {
        $secret = (string) config('collaboration_workspace.slack.signing_secret', '');

        if ($secret === '') {
            return self::NotConfigured;
        }

        if ($signature === null || $signature === '' || $timestamp === null || ! ctype_digit($timestamp)) {
            return self::MissingHeaders;
        }

        $window = (int) config('collaboration_workspace.slack.replay_window_seconds', 300);

        if (abs(($now ?? time()) - (int) $timestamp) > $window) {
            return self::StaleTimestamp;
        }

        return hash_equals($this->sign($secret, $timestamp, $body), $signature) ? null : self::BadSignature;
    }
}
