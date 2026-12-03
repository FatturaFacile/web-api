<?php

declare(strict_types=1);

namespace Modules\CollaborationWorkspace\Application\Services;

use App\Models\User;
use Illuminate\Database\Eloquent\Model;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Facades\Schema;
use Modules\Workflow\Models\WorkflowInstance;
use Modules\Workflow\Services\ApprovableRegistry;
use Throwable;

/**
 * What the approver needs to see of the document behind a workflow instance, gathered without knowing the consumer module: the whitelisted attributes
 * the document exposes to the approval engine first (document_number, counterparty_name, cost_center_name, pdf_url, ...), then the usual columns and
 * relations of the model. Nothing is shown that the engine or the model does not already hold.
 */
final class ApprovalDocumentSummarizer
{
    /** @var list<string> */
    private const array NumberColumns = ['document_number', 'order_number', 'invoice_number', 'request_number', 'report_number', 'quote_number', 'number', 'reference'];

    /** @var list<string> */
    private const array PartyAttributes = ['counterparty_name', 'supplier_name', 'employee_name', 'customer_name', 'contact_name'];

    /** @var list<string> */
    private const array PartyRelations = ['supplier', 'vendor', 'employee', 'contact', 'customer'];

    /** @var list<string> */
    private const array NameColumns = ['company_name', 'legal_name', 'name', 'full_name', 'display_name'];

    public function __construct(private readonly ApprovableRegistry $registry) {}

    /**
     * @return array{subject_type: string, number: string, party: string, amount: float|null, currency: string|null, cost_center: string, requester: string, pdf_url: string|null, document_url: string}
     */
    public function summarize(WorkflowInstance $instance): array
    {
        /** @var Model|null $approvable */
        $approvable = $instance->approvable;
        $attributes = $approvable === null ? [] : $this->registry->attributesOf($approvable);
        $subjectType = ($approvable === null ? null : $this->registry->resolve($approvable::class)) ?? (string) ($instance->subject_type ?? $instance->approvable_type);
        $amount = $attributes['amount'] ?? $attributes['amount_functional'] ?? null;

        return [
            'subject_type' => $subjectType,
            'number' => $this->number($approvable, $attributes),
            'party' => $this->party($approvable, $attributes),
            'amount' => is_numeric($amount) ? (float) $amount : null,
            'currency' => isset($attributes['currency']) ? (string) $attributes['currency'] : null,
            'cost_center' => $this->costCenter($attributes),
            'requester' => $this->requester($instance, $approvable),
            'pdf_url' => isset($attributes['pdf_url']) && is_string($attributes['pdf_url']) && $attributes['pdf_url'] !== '' ? $attributes['pdf_url'] : null,
            'document_url' => rtrim((string) config('app.frontend_url'), '/').'/workflows/inbox?instance='.$instance->id,
        ];
    }

    /**
     * @param  array<string, scalar|null>  $attributes
     */
    private function number(?Model $approvable, array $attributes): string
    {
        foreach (self::NumberColumns as $column) {
            $value = $attributes[$column] ?? $approvable?->getAttribute($column);

            if (is_scalar($value) && (string) $value !== '') {
                return (string) $value;
            }
        }

        return '';
    }

    /**
     * @param  array<string, scalar|null>  $attributes
     */
    private function party(?Model $approvable, array $attributes): string
    {
        foreach (self::PartyAttributes as $key) {
            if (isset($attributes[$key]) && (string) $attributes[$key] !== '') {
                return (string) $attributes[$key];
            }
        }

        if ($approvable === null) {
            return '';
        }

        foreach (self::PartyRelations as $relation) {
            if (! method_exists($approvable, $relation)) {
                continue;
            }

            try {
                $related = $approvable->{$relation}()->first();
            } catch (Throwable) {
                continue;
            }

            if ($related instanceof Model) {
                $name = $this->nameOf($related);

                if ($name !== '') {
                    return $name;
                }
            }
        }

        return '';
    }

    private function nameOf(Model $model): string
    {
        foreach (self::NameColumns as $column) {
            $value = $model->getAttribute($column);

            if (is_string($value) && trim($value) !== '') {
                return trim($value);
            }
        }

        return trim(((string) $model->getAttribute('first_name')).' '.((string) $model->getAttribute('last_name')));
    }

    /**
     * @param  array<string, scalar|null>  $attributes
     */
    private function costCenter(array $attributes): string
    {
        if (isset($attributes['cost_center_name']) && (string) $attributes['cost_center_name'] !== '') {
            return (string) $attributes['cost_center_name'];
        }

        $id = $attributes['cost_center_id'] ?? null;

        if (is_scalar($id) && (string) $id !== '' && Schema::hasTable('cost_centers')) {
            try {
                $row = DB::table('cost_centers')->where('id', (string) $id)->first(['code', 'name']);

                if ($row !== null) {
                    return trim(((string) ($row->code ?? '')).' '.((string) ($row->name ?? '')));
                }
            } catch (Throwable) {
                return '';
            }
        }

        return isset($attributes['cost_center']) ? (string) $attributes['cost_center'] : '';
    }

    private function requester(WorkflowInstance $instance, ?Model $approvable): string
    {
        $id = $approvable === null ? null : $this->registry->requesterOf($approvable);
        $id ??= $instance->created_by === null ? null : (string) $instance->created_by;

        return $id === null ? '' : (string) (User::query()->whereKey($id)->value('name') ?? '');
    }
}
