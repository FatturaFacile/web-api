<?php

declare(strict_types=1);

namespace Modules\CollaborationWorkspace\Application\Services;

use App\Models\User;
use Enterprise\MultiTenant\Services\ModuleAccessGate;
use Illuminate\Database\Eloquent\Model;
use InvalidArgumentException;
use Modules\CollaborationWorkspace\Application\Dto\EntityPreview;
use Throwable;

/**
 * Builds the preview of an ERP record for a chat user, only when that user may read the module of the record in the current company (the permission
 * matrix the web app itself enforces) and the record exists in the company (the tenant scope of the model). A record the user may not see and a record
 * that does not exist look the same to the caller: null, so nothing leaks.
 */
final class EntityPreviewService
{
    public function __construct(
        private readonly ModuleAccessGate $gate,
        private readonly CollaborationDictionary $dictionary,
        private readonly AmountFormatter $amounts,
    ) {}

    /**
     * Must run inside the tenant context of the company.
     *
     * @param  array{segment: string, id: string}  $reference
     */
    public function preview(User $user, string $tenantId, array $reference, string $locale): ?EntityPreview
    {
        /** @var array<string, mixed>|null $definition */
        $definition = config('collaboration_workspace.unfurl.entities.'.$reference['segment']);

        if (! is_array($definition)) {
            return null;
        }

        try {
            if (! $this->gate->allows($user, $tenantId, (string) $definition['module'], 'read')) {
                return null;
            }
        } catch (InvalidArgumentException) {
            return null;
        }

        $class = (string) $definition['class'];

        if (! class_exists($class) || ! is_subclass_of($class, Model::class)) {
            return null;
        }

        try {
            /** @var Model|null $record */
            $record = $class::query()->find($reference['id']);
        } catch (Throwable) {
            return null;
        }

        if ($record === null) {
            return null;
        }

        $type = (string) $definition['type'];
        $amount = $this->first($record, (array) $definition['amount']);
        $currency = $this->first($record, (array) $definition['currency']);
        $status = $this->first($record, (array) $definition['status']);
        $text = fn (string $key): string => $this->dictionary->text($locale, 'COLLAB_WS.UNFURL.'.$key);

        return new EntityPreview(
            typeLabel: $text('TYPE.'.strtoupper($type)),
            title: $this->first($record, (array) $definition['title']) ?? $reference['id'],
            party: $this->first($record, (array) $definition['party']),
            amount: $amount !== null && is_numeric($amount) ? $this->amounts->format((float) $amount, $currency, $locale) : null,
            status: $status,
            url: rtrim((string) config('app.frontend_url'), '/').'/'.$reference['segment'].'/'.$reference['id'],
            labels: ['party' => $text('FIELD.PARTY'), 'amount' => $text('FIELD.AMOUNT'), 'status' => $text('FIELD.STATUS'), 'open' => $text('BTN.OPEN')],
        );
    }

    /**
     * The first non empty value among attribute names (dotted names reach a relation, as in contact.company_name).
     *
     * @param  list<string>  $paths
     */
    private function first(Model $record, array $paths): ?string
    {
        foreach ($paths as $path) {
            try {
                $value = data_get($record, $path);
            } catch (Throwable) {
                continue;
            }

            if (is_scalar($value) && trim((string) $value) !== '') {
                return trim((string) $value);
            }

            if ($value instanceof \BackedEnum) {
                return (string) $value->value;
            }
        }

        return null;
    }
}
