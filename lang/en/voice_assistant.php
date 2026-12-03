<?php

declare(strict_types=1);

return [
    'messages' => [
        'linking_created' => 'The voice assistant has been linked.',
        'linking_updated' => 'The voice assistant settings have been saved.',
        'linking_revoked' => 'The voice assistant has been unlinked.',
        'pin_saved' => 'The Voice PIN has been saved.',
        'pin_reset' => 'The Voice PIN has been removed. Set a new one to use the protected commands.',
        'pairing_created' => 'Pairing code created. It is valid for ten minutes.',
        'pairing_redeemed' => 'The device has been paired.',
        'oauth_authorized' => 'The account linking has been approved.',
    ],
    'errors' => [
        'pin_format' => 'The Voice PIN must be made of :min to :max digits.',
        'pin_mismatch' => 'The two PINs do not match.',
        'pin_owner_only' => 'Only the owner of the linking can set the Voice PIN.',
        'unknown_intent' => 'The voice intent ":intent" does not exist.',
        'not_your_linking' => 'This voice assistant belongs to another user.',
        'not_your_log' => 'This voice command belongs to another user.',
        'oauth_client_title' => 'Account linking refused',
        'oauth_client' => 'The client or the redirect URI is not registered, or the client requires PKCE.',
        'oauth_invalid_grant' => 'The authorization code or the refresh token is invalid or expired.',
        'pairing_title' => 'Pairing refused',
        'pairing_invalid' => 'The pairing code is invalid or expired.',
        'token_title' => 'Voice token refused',
        'token_invalid' => 'The voice access token is invalid, expired or revoked.',
        'stt_title' => 'Speech recognition failed',
        'stt_empty' => 'No speech was recognised in the audio.',
        'stt_not_configured' => 'No speech to text provider is configured.',
        'stt_rejected' => 'The speech to text provider refused the audio.',
        'stt_unreachable' => 'The speech to text provider cannot be reached.',
    ],
];
