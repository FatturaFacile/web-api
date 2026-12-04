<?php

declare(strict_types=1);

namespace Modules\VoiceAssistants\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Enterprise\MultiTenant\Concerns\AllowsGlobalRecords;

/**
 * A localised text of the voice assistants: a spoken answer, a prompt or a sample utterance of an intent. Rows without a tenant are the global defaults
 * filled by the seeders (read-only); a company may add its own row for the same key and locale, which then wins.
 *
 * @property string $id
 * @property string|null $tenant_id
 * @property string $kind spoken|prompt|utterance
 * @property string $template_key
 * @property string $locale
 * @property string $body
 */
final class VoiceTextTemplate extends BaseEnterpriseModel
{
    use AllowsGlobalRecords;

    public const string KIND_SPOKEN = 'spoken';

    public const string KIND_PROMPT = 'prompt';

    public const string KIND_UTTERANCE = 'utterance';

    protected $table = 'voice_text_templates';
}
