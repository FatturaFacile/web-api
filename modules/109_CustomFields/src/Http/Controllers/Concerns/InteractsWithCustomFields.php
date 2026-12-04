<?php

declare(strict_types=1);

namespace Modules\CustomFields\Http\Controllers\Concerns;

use Modules\CustomFields\Application\Services\CustomFieldsDictionary;
use Modules\CustomFields\Domain\Enums\CustomFieldEntity;
use Symfony\Component\HttpKernel\Exception\NotFoundHttpException;

/**
 * Message lookup (CUSTOM_FIELDS.MSG.<key> of the seeded dictionary) and route entity resolution of the custom fields controllers.
 */
trait InteractsWithCustomFields
{
    private function message(string $key): string
    {
        return app(CustomFieldsDictionary::class)->message($key);
    }

    private function entity(string $value): CustomFieldEntity
    {
        return CustomFieldEntity::tryFrom($value) ?? throw new NotFoundHttpException;
    }
}
