<?php

declare(strict_types=1);

namespace Modules\CertifiedMailNlpGateway\Application\Services;

use App\Models\Tenant;
use App\Services\Tenancy\TenantContext;
use Illuminate\Support\Collection;
use Modules\CertifiedMailNlpGateway\Domain\Exceptions\CertifiedMailException;
use Modules\CertifiedMailNlpGateway\Models\CertifiedMessage;
use Modules\CertifiedMailNlpGateway\Models\CertifiedReplyTemplate;

/**
 * Pre-approved reply templates: the system templates (seeded, global, read-only) and the templates of the company, rendered against the act with the
 * variables {{case_number}}, {{protocol}}, {{entity_name}}, {{authority}}, {{date}}, {{amount}} and {{company_name}}.
 */
final class TemplateService
{
    /**
     * @var list<string>
     */
    public const array VARIABLES = ['case_number', 'protocol', 'entity_name', 'authority', 'date', 'amount', 'company_name'];

    public function __construct(private readonly TenantContext $tenantContext) {}

    /**
     * @param  array<string, mixed>  $filters
     * @return Collection<int, CertifiedReplyTemplate>
     */
    public function list(array $filters = []): Collection
    {
        return CertifiedReplyTemplate::query()
            ->when(isset($filters['jurisdiction']), static fn ($query) => $query->where('jurisdiction', $filters['jurisdiction']))
            ->when(isset($filters['locale']), static fn ($query) => $query->where('locale', $filters['locale']))
            ->when(isset($filters['category']), static fn ($query) => $query->whereRaw('CAST(applicable_categories AS TEXT) LIKE ?', ['%"'.$filters['category'].'"%']))
            ->when(! isset($filters['include_inactive']), static fn ($query) => $query->where('is_active', true))
            ->orderBy('jurisdiction')->orderBy('code')->orderBy('locale')
            ->get();
    }

    public function find(string $id): CertifiedReplyTemplate
    {
        return CertifiedReplyTemplate::query()->find($id) ?? throw CertifiedMailException::notFound('template_not_found');
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public function create(array $data): CertifiedReplyTemplate
    {
        $template = new CertifiedReplyTemplate($data + ['is_active' => true]);
        $template->tenant_id = $this->tenantContext->getTenantId();
        $template->is_system = false;
        $template->variables = self::VARIABLES;
        $template->save();

        return $template;
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public function update(string $id, array $data): CertifiedReplyTemplate
    {
        $template = $this->editable($id);
        $template->fill($data)->save();

        return $template->refresh();
    }

    public function delete(string $id): void
    {
        $this->editable($id)->delete();
    }

    /**
     * @return array{subject: string, body: string, variables: array<string, string>}
     */
    public function render(string $templateId, string $messageId): array
    {
        $template = $this->find($templateId);
        $message = CertifiedMessage::query()->find($messageId) ?? throw CertifiedMailException::notFound('message_not_found');
        $variables = $this->variables($message, $template->locale);

        return [
            'subject' => $this->interpolate($template->subject_template, $variables),
            'body' => $this->interpolate($template->body_template, $variables),
            'variables' => $variables,
        ];
    }

    /**
     * @return array<string, string>
     */
    public function variables(CertifiedMessage $message, string $locale): array
    {
        $amount = $message->amount === null ? '' : trim($message->currency.' '.number_format((float) $message->amount, 2, $locale === 'en' ? '.' : ',', $locale === 'en' ? ',' : '.'));

        return [
            'case_number' => (string) ($message->case_reference ?? ''),
            'protocol' => (string) ($message->pec_message_id ?? $message->message_id),
            'entity_name' => (string) ($message->issuing_authority ?? $message->from_address ?? ''),
            'authority' => (string) ($message->issuing_authority ?? ''),
            'date' => now()->locale($locale)->isoFormat('L'),
            'amount' => $amount,
            'company_name' => (string) Tenant::query()->find($this->tenantContext->getTenantId())?->getAttribute('legal_name'),
        ];
    }

    /**
     * @param  array<string, string>  $variables
     */
    public function interpolate(string $text, array $variables): string
    {
        return (string) preg_replace_callback('/\{\{\s*([a-z_]+)\s*\}\}/', static fn (array $match): string => $variables[$match[1]] ?? '', $text);
    }

    /**
     * The template when the company owns it; a system (global) template is never editable and is refused with its own reason.
     */
    public function editable(string $id): CertifiedReplyTemplate
    {
        $template = $this->find($id);

        if ($template->is_system || $template->tenant_id === null) {
            throw CertifiedMailException::forbidden('template_system_readonly');
        }

        return $template;
    }
}
