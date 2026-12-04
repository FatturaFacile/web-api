<?php

declare(strict_types=1);

/**
 * Messages of the API of the tenant sandbox and demo provisioning (Mod 105). The texts of the demo screens are rows of demo_ui_contents, not of this file.
 *
 * @return array<string, mixed>
 */
return [
    'errors' => [
        'title' => 'Sandbox request refused',
        'production_tenant' => 'This action is not allowed on a production tenant.',
        'not_a_sandbox' => 'The active tenant is not a sandbox or demo environment.',
        'unknown_blueprint' => 'The demo profile ":code" does not exist.',
        'cannot_reset' => 'The sandbox cannot be reset now: it is still being prepared, has expired or was purged.',
        'not_ready' => 'The environment is not ready yet.',
        'invalid_access_token' => 'The access token of this demo environment is missing or wrong.',
        'unknown_persona' => 'The role ":persona" is not available in this environment.',
        'not_a_member' => 'You are not a member of this sandbox.',
        'source_not_cloneable' => 'This tenant cannot be cloned: it does not exist or it is itself a sandbox.',
        'snapshot_missing' => 'The demo snapshot ":code" is not available.',
    ],
    'messages' => [
        'launched' => 'The demo environment is being prepared.',
        'clone_opened' => 'The staging sandbox is being prepared.',
        'reset' => 'The sandbox was restored to its clean state.',
        'purged' => 'The sandbox was deleted.',
    ],
];
