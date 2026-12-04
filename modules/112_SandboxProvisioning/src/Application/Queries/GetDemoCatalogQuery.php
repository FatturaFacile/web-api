<?php

declare(strict_types=1);

namespace Modules\SandboxProvisioning\Application\Queries;

use Modules\SandboxProvisioning\Application\Services\DemoTextRepository;
use Modules\SandboxProvisioning\Application\Services\SandboxEnvironmentService;
use Modules\SandboxProvisioning\Application\Services\SandboxStatusPresenter;
use Modules\SandboxProvisioning\Models\DemoSeedBlueprint;

/**
 * The public catalog of the login launcher: the active blueprints with their localized titles, descriptions and personas, and every text of the demo screens.
 */
final class GetDemoCatalogQuery
{
    public function __construct(
        private readonly DemoTextRepository $texts,
        private readonly SandboxStatusPresenter $presenter,
        private readonly SandboxEnvironmentService $environments,
    ) {}

    /**
     * @return array<string, mixed>
     */
    public function handle(string $locale): array
    {
        $locale = DemoTextRepository::normalize($locale);
        $blueprints = [];

        foreach (DemoSeedBlueprint::query()->where('is_active', true)->orderBy('sort_order')->get() as $blueprint) {
            $profile = $blueprint->company_profile;
            $blueprints[] = [
                'code' => $blueprint->code,
                'environment_type' => $blueprint->environment_type->value,
                'badge_code' => $blueprint->environment_type->badgeCode(),
                'country_code' => $blueprint->country_code,
                'default_locale' => $blueprint->default_locale,
                'title' => $blueprint->title($locale),
                'description' => $blueprint->description($locale),
                'company' => ['name' => $profile['name'] ?? null, 'city' => $profile['city'] ?? null],
                'personas' => $this->presenter->definitionsOf($blueprint, $locale),
            ];
        }

        return [
            'locale' => $locale,
            'ttl_hours' => $this->environments->ttl(null),
            'blueprints' => $blueprints,
            'texts' => $this->texts->texts($locale),
        ];
    }
}
