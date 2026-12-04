<?php

declare(strict_types=1);

namespace Modules\Platform\Localization\Customizer\Application\Services;

use Illuminate\Support\Facades\DB;
use Modules\Platform\Localization\Customizer\Application\Data\OverrideVerdict;
use Modules\Platform\Localization\Customizer\Domain\Contracts\ITranslationProtectionStrategy;
use Modules\Platform\Localization\Customizer\Domain\Enums\CustomizerLocale;
use Modules\Platform\Localization\Customizer\Domain\Services\IcuPlaceholderValidator;
use Modules\Platform\Localization\Customizer\Domain\Services\ModuleScopeResolver;
use Modules\Platform\Localization\Customizer\Domain\ValueObjects\ProtectionDecision;
use Modules\Platform\Localization\Domain\ValueObjects\TranslationKey;
use Modules\Platform\Localization\Infrastructure\Persistence\DictionaryBuilder;

/**
 * The single gate every proposed override passes (editor save, batch upsert, import, preset application): the key must exist in the
 * system dictionary, the text must not be empty, a statutory text is refused, a fiscal label needs the acknowledgement, and every
 * placeholder of the system text must survive. The system dictionaries are read once per locale for the life of the validator.
 */
final class OverrideValidator
{
    public const int MAX_LENGTH = 5000;

    /** @var array<string, array<string, string>> */
    private array $systemDictionaries = [];

    /** @var array<string, string>|null */
    private ?array $storedScopes = null;

    public function __construct(
        private readonly DictionaryBuilder $builder,
        private readonly IcuPlaceholderValidator $placeholders,
        private readonly ITranslationProtectionStrategy $protection,
    ) {}

    public function validate(string $key, CustomizerLocale $locale, string $value, bool $acknowledgedFiscalWarning): OverrideVerdict
    {
        $scope = ModuleScopeResolver::forKey($key, $this->storedScopes()[$key] ?? null);
        $reject = static fn (string $reason, array $errors = [], ?ProtectionDecision $decision = null, ?string $default = null): OverrideVerdict => new OverrideVerdict(OverrideVerdict::REJECTED, $key, $locale, $value, $reason, $errors, $decision, $default, $scope);

        if (! TranslationKey::isValid($key)) {
            return $reject('invalid_key');
        }

        $default = $this->systemDictionary($locale)[$key] ?? null;

        if ($default === null) {
            return $reject('unknown_key');
        }

        if (trim($value) === '') {
            return $reject('empty_value', default: $default);
        }

        if (mb_strlen($value) > self::MAX_LENGTH) {
            return $reject('too_long', default: $default);
        }

        $decision = $this->protection->decide($key);

        if ($decision->blocks()) {
            return $reject('fiscal_protected', [], $decision, $default);
        }

        if ($decision->needsAcknowledgement() && ! $acknowledgedFiscalWarning) {
            return $reject('fiscal_acknowledgement_required', [], $decision, $default);
        }

        $result = $this->placeholders->validate($default, $value);

        if (! $result->isValid()) {
            return $reject('invalid_placeholders', $result->errors(), $decision, $default);
        }

        return new OverrideVerdict($decision->isProtected() ? OverrideVerdict::WARNING : OverrideVerdict::VALID, $key, $locale, $value, null, [], $decision, $default, $scope);
    }

    /**
     * The system dictionary of a locale (default texts), without any tenant layer.
     *
     * @return array<string, string>
     */
    public function systemDictionary(CustomizerLocale $locale): array
    {
        return $this->systemDictionaries[$locale->value] ??= $this->builder->system($locale->dictionaryLocale());
    }

    /**
     * @return array<string, string>
     */
    private function storedScopes(): array
    {
        if ($this->storedScopes === null) {
            $this->storedScopes = DB::table('translations')
                ->whereNull('tenant_id')
                ->whereNotNull('module_scope')
                ->distinct()
                ->pluck('module_scope', 'key')
                ->map(static fn (mixed $scope): string => (string) $scope)
                ->all();
        }

        return $this->storedScopes;
    }
}
