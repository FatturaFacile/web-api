<?php

declare(strict_types=1);

return [
    'messages' => [
        'bundle' => 'Translation bundle loaded.',
        'entries' => 'Dictionary entries loaded.',
        'saved' => 'Translations saved.',
        'reset' => 'Translations reset to the system default.',
        'import_preview' => 'Import preview: nothing was saved.',
        'import_committed' => 'Translations imported.',
        'presets' => 'Terminology presets loaded.',
        'preset_preview' => 'Preset preview loaded.',
        'preset_applied' => 'Terminology preset applied.',
        'preset_rolled_back' => 'Terminology preset rolled back.',
    ],
    'validation' => [
        'reset_scope' => 'Choose the keys, a module scope or all overrides to reset.',
    ],
    'errors' => [
        'unknown_locale_title' => 'Unknown locale',
        'unknown_locale' => 'The locale :locale is not supported. Use it-CH, it-IT, de-CH, fr-CH or en-US.',
        'metadata_forbidden_title' => 'Metadata not available',
        'metadata_forbidden' => 'Only the administrators of the company can read the translation metadata.',
        'invalid_override_title' => 'Invalid translation',
        'unsupported_locale' => 'The locale :locale cannot be customised.',
        'import_invalid_title' => 'Invalid import file',
        'import_unreadable' => 'The uploaded file could not be read.',
        'import_invalid' => 'The file cannot be imported (:reason).',
        'fiscal_protected_title' => 'Statutory text',
        'fiscal_protected' => 'A statutory text of official documents cannot be customised.',
        'fiscal_acknowledgement_required' => 'The text :key is a fiscal label: acknowledge the fiscal warning to customise it.',
        'rejected_title' => 'Translations rejected',
        'rejected' => ':count translation(s) were rejected and nothing was saved.',
        'preset_not_found_title' => 'Preset not found',
    ],
];
