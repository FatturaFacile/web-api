{{-- Contractual FX price-revision clause of a quote in a pegged foreign currency (Issue #455): title and text come from the PDF.QUOTE.FX_CLAUSE.* translations of the API. --}}
<div class="fx-clause" data-test="fx-clause">
    <h2>{{ $clause['title'] }}</h2>
    <div class="muted">{{ $clause['rate_line'] }} · {{ $clause['source'] }} · ± {{ $clause['threshold'] }}%</div>
    <div>{{ $clause['body'] }}</div>
</div>
