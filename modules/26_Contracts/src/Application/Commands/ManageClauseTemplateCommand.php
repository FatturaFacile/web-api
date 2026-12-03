<?php

declare(strict_types=1);

namespace Modules\Contracts\Application\Commands;

final readonly class ManageClauseTemplateCommand
{
    public const string ACTION_CREATE = 'create';

    public const string ACTION_UPDATE = 'update';

    public const string ACTION_DELETE = 'delete';

    /**
     * @param  array<string, string>|null  $titleTranslations
     * @param  array<string, string>|null  $bodyTranslations
     */
    public function __construct(
        public string $action,
        public string $tenantId,
        public ?string $templateId = null,
        public ?string $code = null,
        public ?string $category = null,
        public ?string $title = null,
        public ?array $titleTranslations = null,
        public ?string $body = null,
        public ?array $bodyTranslations = null,
        public bool $isOnerousArt1341 = false,
        public string $governingLaw = 'CH_OR',
        public bool $isActive = true,
        public int $sortOrder = 0,
        public ?string $actorUserId = null,
    ) {}
}
