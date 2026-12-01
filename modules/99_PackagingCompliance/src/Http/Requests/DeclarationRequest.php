<?php

declare(strict_types=1);

namespace Modules\PackagingCompliance\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Illuminate\Validation\Validator;
use Modules\PackagingCompliance\Application\Services\PackagingDictionary;
use Modules\PackagingCompliance\Domain\Enums\DeclarationForm;
use Modules\PackagingCompliance\Domain\Enums\PeriodType;

/**
 * Preview or generation of a periodic declaration.
 */
final class DeclarationRequest extends FormRequest
{
    public function authorize(): bool
    {
        return true;
    }

    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return [
            'country_iso' => ['required', 'string', Rule::in(['IT', 'CH'])],
            'consortium_or_form_code' => ['required', Rule::enum(DeclarationForm::class)],
            'period_type' => ['required', Rule::enum(PeriodType::class)],
            'period_start' => ['required', 'date'],
            'period_end' => ['nullable', 'date', 'after_or_equal:period_start'],
        ];
    }

    /**
     * @return list<callable(Validator): void>
     */
    public function after(): array
    {
        return [function (Validator $validator): void {
            $form = DeclarationForm::tryFrom((string) $this->input('consortium_or_form_code'));

            if ($form !== null && $form->country() !== strtoupper((string) $this->input('country_iso'))) {
                $validator->errors()->add('consortium_or_form_code', app(PackagingDictionary::class)->text($this->user()->locale ?? app()->getLocale(), 'PKG.ERR.form_country_mismatch'));
            }
        }];
    }
}
