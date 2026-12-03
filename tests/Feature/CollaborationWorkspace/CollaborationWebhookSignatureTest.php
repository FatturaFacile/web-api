<?php

declare(strict_types=1);

use Illuminate\Testing\TestResponse;
use Modules\CollaborationWorkspace\Infrastructure\Security\SlackSignatureVerifier;

const COLLAB_SLACK_SECRET = 'slack-signing-secret';

beforeEach(function (): void {
    config(['collaboration_workspace.slack.signing_secret' => COLLAB_SLACK_SECRET]);
});

function collabSlackPost(object $test, string $path, string $body, ?string $secret = COLLAB_SLACK_SECRET, ?int $timestamp = null): TestResponse
{
    $timestamp ??= time();
    $headers = ['CONTENT_TYPE' => 'application/json'];

    if ($secret !== null) {
        $headers['HTTP_X_SLACK_REQUEST_TIMESTAMP'] = (string) $timestamp;
        $headers['HTTP_X_SLACK_SIGNATURE'] = (new SlackSignatureVerifier)->sign($secret, (string) $timestamp, $body);
    }

    return $test->call('POST', $path, [], [], [], $headers, $body);
}

test('a signed Slack URL verification is answered with its challenge', function (): void {
    collabSlackPost($this, '/api/webhooks/collaboration/slack/events', json_encode(['type' => 'url_verification', 'challenge' => 'abc123']))
        ->assertOk()
        ->assertJson(['challenge' => 'abc123']);
});

test('Slack callbacks without a valid signature are refused before anything is read', function (): void {
    $body = json_encode(['type' => 'url_verification', 'challenge' => 'abc123']);

    collabSlackPost($this, '/api/webhooks/collaboration/slack/events', $body, null)->assertUnauthorized();
    collabSlackPost($this, '/api/webhooks/collaboration/slack/events', $body, 'wrong-secret')->assertUnauthorized();
    collabSlackPost($this, '/api/webhooks/collaboration/slack/events', $body, COLLAB_SLACK_SECRET, time() - 3600)->assertUnauthorized();
    collabSlackPost($this, '/api/webhooks/collaboration/slack/interactions', 'payload=%7B%7D', 'wrong-secret')->assertUnauthorized();
});

test('the Teams endpoint refuses a request without a Bot Framework bearer token', function (): void {
    $this->postJson('/api/webhooks/collaboration/teams/messages', ['type' => 'message'])->assertUnauthorized();
    $this->postJson('/api/webhooks/collaboration/teams/messages', ['type' => 'message'], ['Authorization' => 'Bearer not.a.jwt'])->assertUnauthorized();
});
