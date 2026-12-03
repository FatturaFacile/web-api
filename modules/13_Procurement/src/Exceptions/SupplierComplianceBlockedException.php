<?php

declare(strict_types=1);

namespace Modules\Procurement\Exceptions;

use DomainException;
use Illuminate\Http\JsonResponse;
use Symfony\Component\HttpFoundation\Response;

/**
 * A purchase order or a payment was refused because the supplier has a blocking document issue (missing, rejected or
 * expired) in its compliance dossier. The message is already translated; the stable code, the scope and the offending
 * documents travel in the response so clients can show them.
 */
final class SupplierComplianceBlockedException extends DomainException
{
    public const string ErrorCode = 'supplier_compliance_blocked';

    /**
     * @param  'PURCHASE_ORDER'|'PAYMENT'  $scope
     * @param  list<array{requirement_id: string, code: string, reason: string}>  $issues
     */
    public function __construct(string $message, public readonly string $scope, public readonly string $supplierId, public readonly array $issues)
    {
        parent::__construct($message);
    }

    /**
     * RFC 7807 problem details that also carry the errors of a validation response, so every client shows the message.
     */
    public function render(): JsonResponse
    {
        return response()->json([
            'type' => 'https://httpstatuses.com/422',
            'title' => 'Supplier Compliance Block',
            'status' => Response::HTTP_UNPROCESSABLE_ENTITY,
            'detail' => $this->getMessage(),
            'message' => $this->getMessage(),
            'errors' => ['supplier_compliance' => [$this->getMessage()]],
            'instance' => request()->getRequestUri(),
            'invalid_params' => [['code' => self::ErrorCode, 'params' => ['scope' => $this->scope, 'supplier_id' => $this->supplierId, 'issues' => $this->issues]]],
        ], Response::HTTP_UNPROCESSABLE_ENTITY, ['Content-Type' => 'application/problem+json']);
    }
}
